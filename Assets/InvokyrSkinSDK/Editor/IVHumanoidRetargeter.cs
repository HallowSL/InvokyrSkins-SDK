using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace InvokyrSkinSDK.Editor
{
    /// <summary>
    /// Humanoid → Invokyr rig. Source: any model imported as Humanoid (Mixamo, VRoid/VRM, Blender, creatures).
    /// 1. rebuild the target character's skeleton from Data/character_rigs.json and build a Humanoid Avatar for it;
    /// 2. scale the source by head or hip height (× multiplier);
    /// 3. pose-match: MuscleSpace (HumanPoseHandler game → source, then an exact per-limb direction pass),
    ///    BoneDirections (direction pass only) or None; metacarpal fix and palm-roll matching on the hands;
    /// 4a. FollowRig: keep the model's skeleton; write links (model = game * offset), hips offset, top-level
    ///     anchors, arm chains, eyelid/extra links and jiggle chains to a _followrig asset;
    /// 4b. BakeToGameRig: bake every mesh in the matched pose and re-weight it source bone → Humanoid bone →
    ///     game bone, with bindposes from the game skeleton, so the plugin can re-bind it by name.
    /// </summary>
    public static class IVHumanoidRetargeter
    {
        public class Result { public GameObject prefab; public IVFollowRigAsset followRig; public string log; }

        public static Result Retarget(IVSkinDefinition def)
        {
            if (!def.humanoidSource) throw new Exception("Set 'Humanoid Source' to a model imported as Humanoid.");
            var log = new StringBuilder();
            var rs = def.retarget;
            var rig = IVRigDatabase.Get(def.character);
            var outDir = Path.GetDirectoryName(AssetDatabase.GetAssetPath(def)).Replace('\\', '/');
            var baseName = $"{def.humanoidSource.name}_IV_{def.character}";

            var gameGo = IVRigDatabase.BuildSkeleton(rig, out var game);
            var gameAvatar = IVRigDatabase.BuildAvatar(gameGo, game);
            var src = (GameObject)PrefabUtility.InstantiatePrefab(def.humanoidSource);
            if (src == null) src = Object.Instantiate(def.humanoidSource);
            PrefabUtility.UnpackPrefabInstance(src, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            src.name = baseName;
            try
            {
                var anim = src.GetComponentInChildren<Animator>();
                if (!anim || !anim.avatar || !anim.avatar.isHuman) throw new Exception($"{def.humanoidSource.name}: Rig ▸ Animation Type must be Humanoid (Apply), and the Avatar must be valid.");
                var map = SourceMap(anim, rs.fixMetacarpals, log);

                // ---- scale
                float s = 1f;
                if (rs.scaleBy != IVScaleBy.None)
                {
                    float gh = rs.scaleBy == IVScaleBy.HeadHeight ? IVRigDatabase.HeadHeight(game, gameGo.transform) : IVRigDatabase.HipHeight(game, gameGo.transform);
                    var sb = rs.scaleBy == IVScaleBy.HeadHeight ? HumanBodyBones.Head : HumanBodyBones.Hips;
                    float sh = map.TryGetValue(sb, out var st) ? src.transform.InverseTransformPoint(st.position).y : 0;
                    if (sh > 1e-3f) s = gh / sh;
                }
                s *= Mathf.Max(0.01f, rs.scaleMultiplier);
                src.transform.localScale = src.transform.localScale * s;
                log.AppendLine($"Scale {s:0.###} ({rs.scaleBy} × {rs.scaleMultiplier})");

                // ---- pose match
                var hipsPos = map[HumanBodyBones.Hips].position;
                if (rs.poseMatch == IVPoseMatch.MuscleSpace)
                {
                    var gp = new HumanPoseHandler(gameAvatar, gameGo.transform);
                    var sp = new HumanPoseHandler(anim.avatar, anim.transform);
                    var pose = new HumanPose(); gp.GetHumanPose(ref pose);
                    var spose = new HumanPose(); sp.GetHumanPose(ref spose);
                    pose.bodyPosition = spose.bodyPosition; pose.bodyRotation = spose.bodyRotation;
                    // keep the source fingers: the reference avatar's fingers are lined up by direction instead
                    for (int i = 55; i < pose.muscles.Length && i < spose.muscles.Length; i++) pose.muscles[i] = spose.muscles[i];
                    sp.SetHumanPose(ref pose);
                    gp.Dispose(); sp.Dispose();
                    map[HumanBodyBones.Hips].position = hipsPos;
                }
                if (rs.poseMatch != IVPoseMatch.None)
                {
                    foreach (var (a, b) in IVHumanoidMap.Directions)
                    {
                        if (!map.TryGetValue(a, out var sa) || !map.TryGetValue(b, out var sb2)) continue;
                        if (!game.TryGetValue(IVHumanoidMap.GameBones[a], out var ga) || !game.TryGetValue(IVHumanoidMap.GameBones[b], out var gb)) continue;
                        var sd = sb2.position - sa.position; var gd = gb.position - ga.position;
                        if (sd.sqrMagnitude < 1e-10f || gd.sqrMagnitude < 1e-10f) continue;
                        sa.rotation = Quaternion.FromToRotation(sd, gd) * sa.rotation;
                    }
                    if (rs.matchPalmRoll) { PalmRoll(map, game, true, log); PalmRoll(map, game, false, log); }
                }

                Result res = rs.rigMode == IVRetargetRigMode.FollowRig
                    ? BuildFollowRig(def, src, anim, map, gameGo, game, outDir, baseName, log)
                    : BakeToGameRig(def, src, anim, map, gameGo, game, rig, outDir, baseName, log);
                res.log = log.ToString();
                def.prefab = res.prefab;
                def.followRig = res.followRig;
                def.rigMode = rs.rigMode == IVRetargetRigMode.FollowRig ? IVRigMode.FollowRig : IVRigMode.GameRig;
                def.mode = rs.mode;
                IVAutoMapper.MapParts(def);
                EditorUtility.SetDirty(def); AssetDatabase.SaveAssets();
                Debug.Log("[InvokyrSkins] Retarget log:\n" + res.log);
                return res;
            }
            finally
            {
                Object.DestroyImmediate(src); Object.DestroyImmediate(gameGo); Object.DestroyImmediate(gameAvatar);
            }
        }

        // ------------------------------------------------------------ source bone map (+ metacarpal fix)
        static Dictionary<HumanBodyBones, Transform> SourceMap(Animator anim, bool fixMeta, StringBuilder log)
        {
            var m = new Dictionary<HumanBodyBones, Transform>();
            foreach (HumanBodyBones hb in Enum.GetValues(typeof(HumanBodyBones)))
            {
                if (hb == HumanBodyBones.LastBone) continue;
                var t = anim.GetBoneTransform(hb);
                if (t) m[hb] = t;
            }
            if (!fixMeta) return m;
            foreach (var (name, p, i, d) in IVHumanoidMap.Fingers)
            {
                if (!m.TryGetValue(p, out var tp) || !m.TryGetValue(i, out var ti) || !m.TryGetValue(d, out var td)) continue;
                bool meta = tp.name.ToLowerInvariant().Contains("meta") || tp.name.ToLowerInvariant().Contains("carpal");
                // Unreal-style: index_metacarpal_l → index_01 → index_02 → index_03; Unity maps metacarpal as Proximal
                if (meta && td.childCount > 0 && ti.parent == tp && td.parent == ti)
                {
                    var tip = td.GetChild(0);
                    m[p] = ti; m[i] = td; m[d] = tip;
                    log.AppendLine($"Fixed {name}: {tp.name} is a metacarpal → proximal={ti.name}, intermediate={td.name}, distal={tip.name}");
                }
            }
            return m;
        }

        static void PalmRoll(Dictionary<HumanBodyBones, Transform> m, Dictionary<string, Transform> g, bool left, StringBuilder log)
        {
            var hand = left ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand;
            var idx = left ? HumanBodyBones.LeftIndexProximal : HumanBodyBones.RightIndexProximal;
            var lit = left ? HumanBodyBones.LeftLittleProximal : HumanBodyBones.RightLittleProximal;
            var mid = left ? HumanBodyBones.LeftMiddleProximal : HumanBodyBones.RightMiddleProximal;
            if (!m.TryGetValue(hand, out var sh) || !m.TryGetValue(idx, out var si) || !m.TryGetValue(lit, out var sl)) return;
            var sfx = left ? ".l" : ".r";
            if (!g.TryGetValue("hand" + sfx, out var gh) || !g.TryGetValue("index1" + sfx, out var gi) || !g.TryGetValue("pinky1" + sfx, out var gl)) return;
            var axis = (m.TryGetValue(mid, out var sm) ? sm.position : (si.position + sl.position) * 0.5f) - sh.position;
            if (axis.sqrMagnitude < 1e-8f) return;
            var sn = Vector3.Cross(si.position - sh.position, sl.position - sh.position);
            var gn = Vector3.Cross(gi.position - gh.position, gl.position - gh.position);
            sn = Vector3.ProjectOnPlane(sn, axis); gn = Vector3.ProjectOnPlane(gn, axis);
            if (sn.sqrMagnitude < 1e-10f || gn.sqrMagnitude < 1e-10f) return;
            float ang = Vector3.SignedAngle(sn, gn, axis);
            if (Mathf.Abs(ang) < 1f) return;
            // spread the twist: half on a forearm twist bone if the model has one, rest on the hand
            var lower = m.TryGetValue(left ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm, out var lo) ? lo : null;
            var twist = lower ? lower.GetComponentsInChildren<Transform>().FirstOrDefault(t => t != lower && t.name.ToLowerInvariant().Contains("twist") && !t.IsChildOf(sh)) : null;
            if (twist) { twist.rotation = Quaternion.AngleAxis(ang * 0.5f, axis) * twist.rotation; sh.rotation = Quaternion.AngleAxis(ang * 0.5f, axis) * sh.rotation; }
            else sh.rotation = Quaternion.AngleAxis(ang, axis) * sh.rotation;
            log.AppendLine($"Palm roll matched {(left ? "left" : "right")} hand: {ang:0.#}°" + (twist ? $" (half on {twist.name})" : ""));
        }

        // ------------------------------------------------------------ FollowRig
        static Result BuildFollowRig(IVSkinDefinition def, GameObject src, Animator anim, Dictionary<HumanBodyBones, Transform> map,
            GameObject gameGo, Dictionary<string, Transform> game, string outDir, string baseName, StringBuilder log)
        {
            var root = src.transform;
            string P(Transform t) => AnimationUtility.CalculateTransformPath(t, root);
            var d = new IVFollowRigData();
            var hips = map[HumanBodyBones.Hips];
            var gHips = game["root.x"];
            d.hips = P(hips); d.gameHips = "root.x";
            d.hipsOffset = IVArr.V(gHips.InverseTransformPoint(hips.position));
            // links parents-first (HumanBodyBones order is roughly hierarchical)
            foreach (var kv in IVHumanoidMap.GameBones)
            {
                if (!map.TryGetValue(kv.Key, out var sb) || !game.TryGetValue(kv.Value, out var gb)) continue;
                d.links.Add(new IVBoneLinkData { bone = P(sb), game = kv.Value, offset = IVArr.Q(Quaternion.Inverse(gb.rotation) * sb.rotation) });
            }
            // top-level: skinned bones that are not under the hips and not its ancestors
            var used = new HashSet<Transform>(src.GetComponentsInChildren<SkinnedMeshRenderer>(true).SelectMany(r => r.bones).Where(b => b));
            foreach (var b in used)
            {
                if (b == hips || b.IsChildOf(hips) || hips.IsChildOf(b)) continue;
                if (b.parent && used.Contains(b.parent) && !(b.parent == hips || hips.IsChildOf(b.parent))) continue; // its parent is anchored already
                d.topLevel.Add(new IVAnchorData { bone = P(b), position = IVArr.V(gHips.InverseTransformPoint(b.position)), rotation = IVArr.Q(Quaternion.Inverse(gHips.rotation) * b.rotation) });
            }
            if (d.topLevel.Count > 0) log.AppendLine($"Anchored {d.topLevel.Count} top-level bone(s) to root.x: " + string.Join(", ", d.topLevel.Select(t => t.bone)));
            if (def.retarget.armIK)
                foreach (var (side, u, l, h, gh) in new[] { ("L", HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, "hand.l"), ("R", HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, "hand.r") })
                    if (map.TryGetValue(u, out var tu) && map.TryGetValue(l, out var tl) && map.TryGetValue(h, out var th))
                        d.arms.Add(new IVArmData { side = side, upper = P(tu), lower = P(tl), hand = P(th), gameHand = gh, gameChest = "spine_05.x" });
            // eyelids → the game's blinking eyelid bones
            var lidNames = game.Keys.Where(k => k.Contains("eyelid_top") || k.Contains("eyelid_bot")).ToList();
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
            {
                var n = t.name.ToLowerInvariant();
                if (!(n.Contains("eyelid") || n.Contains("lid"))) continue;
                bool top = n.Contains("upper") || n.Contains("top"), bot = n.Contains("lower") || n.Contains("bot");
                bool l = n.EndsWith("l") || n.Contains("left") || n.Contains("_l") || n.Contains(".l"), r = n.EndsWith("r") || n.Contains("right") || n.Contains("_r") || n.Contains(".r");
                if (top == bot || l == r) continue;
                var want = lidNames.FirstOrDefault(k => k.StartsWith("c_eyelid_" + (top ? "top" : "bot") + (k.Contains("dupli") ? "_dupli_001" : "") + (l ? ".l" : ".r")) && !k.Contains("_0"));
                if (want == null || !game.TryGetValue(want, out var gl)) continue;
                d.extraLinks.Add(new IVBoneLinkData { bone = P(t), game = want, offset = IVArr.Q(Quaternion.Inverse(gl.rotation) * t.rotation) });
                log.AppendLine($"Eyelid {t.name} → {want}");
            }
            foreach (var x in def.retarget.extraLinks)
            {
                var t = root.GetComponentsInChildren<Transform>(true).FirstOrDefault(b => b.name == x.modelBone);
                if (!t || !game.TryGetValue(x.gameBone ?? "", out var gb)) { log.AppendLine($"Extra link {x.modelBone} → {x.gameBone}: bone not found"); continue; }
                d.extraLinks.Add(new IVBoneLinkData { bone = P(t), game = x.gameBone, offset = IVArr.Q(Quaternion.Inverse(gb.rotation) * t.rotation), position = x.copyPosition });
            }
            foreach (var j in def.retarget.jiggleChains)
            {
                var t = root.GetComponentsInChildren<Transform>(true).FirstOrDefault(b => b.name == j.rootBone);
                if (!t) { log.AppendLine($"Jiggle root {j.rootBone} not found"); continue; }
                d.jiggle.Add(new IVJiggleData { root = P(t), children = j.includeChildren, stiffness = j.stiffness, damping = j.damping, gravity = j.gravity });
            }
            log.AppendLine($"FollowRig: {d.links.Count} links, {d.extraLinks.Count} extra links, {d.arms.Count} IK arms, {d.jiggle.Count} jiggle chains");

            if (def.retarget.includeStaticMeshes) ConvertStaticMeshes(src, outDir, baseName, log);
            Object.DestroyImmediate(anim);
            foreach (var r in src.GetComponentsInChildren<SkinnedMeshRenderer>(true)) r.updateWhenOffscreen = true;

            var asset = AssetDatabase.LoadAssetAtPath<IVFollowRigAsset>($"{outDir}/{baseName}_followrig.asset");
            if (!asset) { asset = ScriptableObject.CreateInstance<IVFollowRigAsset>(); AssetDatabase.CreateAsset(asset, $"{outDir}/{baseName}_followrig.asset"); }
            asset.data = d; EditorUtility.SetDirty(asset);
            var prefab = PrefabUtility.SaveAsPrefabAsset(src, $"{outDir}/{baseName}.prefab");
            return new Result { prefab = prefab, followRig = asset };
        }

        // ------------------------------------------------------------ BakeToGameRig
        static Result BakeToGameRig(IVSkinDefinition def, GameObject src, Animator anim, Dictionary<HumanBodyBones, Transform> map,
            GameObject gameGo, Dictionary<string, Transform> game, IVRigDatabase.CharRig rig, string outDir, string baseName, StringBuilder log)
        {
            if (def.retarget.includeStaticMeshes) ConvertStaticMeshes(src, outDir, baseName, log);
            var srcToHuman = new Dictionary<Transform, HumanBodyBones>();
            foreach (var kv in map) srcToHuman[kv.Value] = kv.Key;
            var bodyBones = rig.renderers.First().bones; // the full skinning bone list shared by all renderers
            var gameBones = bodyBones.Select(n => game.TryGetValue(n, out var t) ? t : null).ToArray();
            var gIndex = new Dictionary<string, int>(); for (int i = 0; i < bodyBones.Count; i++) gIndex[bodyBones[i]] = i;
            var gameRoot = gameGo.transform;
            var outRoot = IVRigDatabase.BuildSkeleton(rig, out var outBones);
            outRoot.name = baseName;
            var outArm = IVRigDatabase.ArmatureOf(outRoot);
            var bind = gameBones.Select(b => b ? b.worldToLocalMatrix * gameRoot.localToWorldMatrix : Matrix4x4.identity).ToArray();
            Directory.CreateDirectory(outDir + "/" + baseName + "_Meshes");

            foreach (var smr in src.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var baked = new Mesh(); smr.BakeMesh(baked, true);
                var m2w = smr.transform.localToWorldMatrix;
                // BakeMesh(useScale:true) already applies the renderer's scale; remove it from the matrix
                m2w = Matrix4x4.TRS(smr.transform.position, smr.transform.rotation, Vector3.one);
                var toRoot = gameRoot.worldToLocalMatrix * m2w;
                var v = baked.vertices; var n = baked.normals; var tg = baked.tangents;
                var bw = smr.sharedMesh.boneWeights; var sb = smr.bones;
                var remap = new int[sb.Length];
                for (int i = 0; i < sb.Length; i++)
                {
                    string gname = "root.x";
                    for (var p = sb[i]; p; p = p.parent) if (srcToHuman.TryGetValue(p, out var hb) && IVHumanoidMap.GameBones.TryGetValue(hb, out var gn)) { gname = gn; break; }
                    remap[i] = gIndex.TryGetValue(gname, out var gi) ? gi : gIndex["root.x"];
                }
                var nbw = new BoneWeight[bw.Length];
                for (int i = 0; i < v.Length; i++)
                {
                    var wv = toRoot.MultiplyPoint3x4(v[i]);
                    if (def.retarget.fitToRig && bw.Length == v.Length)
                    {
                        var w = bw[i]; Vector3 delta = Vector3.zero;
                        void Acc(int bi, float ww) { if (ww <= 0 || bi >= sb.Length || !sb[bi]) return; var gb = gameBones[remap[bi]]; if (!gb) return; delta += ww * (gameRoot.InverseTransformPoint(gb.position) - gameRoot.InverseTransformPoint(JointOf(sb[bi], srcToHuman).position)); }
                        Acc(w.boneIndex0, w.weight0); Acc(w.boneIndex1, w.weight1); Acc(w.boneIndex2, w.weight2); Acc(w.boneIndex3, w.weight3);
                        wv += delta;
                    }
                    v[i] = wv;
                    if (n.Length == v.Length) n[i] = toRoot.MultiplyVector(n[i]).normalized;
                    if (tg.Length == v.Length) { var t3 = toRoot.MultiplyVector(tg[i]).normalized; tg[i] = new Vector4(t3.x, t3.y, t3.z, tg[i].w); }
                    if (bw.Length == v.Length) nbw[i] = Merge(bw[i], remap);
                }
                var mesh = Object.Instantiate(smr.sharedMesh);
                mesh.name = smr.sharedMesh.name + "_IV";
                mesh.ClearBlendShapes(); // blendshapes are baked at their current weights
                mesh.vertices = v; if (n.Length == v.Length) mesh.normals = n; if (tg.Length == v.Length) mesh.tangents = tg;
                mesh.boneWeights = nbw; mesh.bindposes = bind; mesh.RecalculateBounds();
                AssetDatabase.CreateAsset(mesh, $"{outDir}/{baseName}_Meshes/{mesh.name}.asset");

                var go = new GameObject(smr.name);
                go.transform.SetParent(outRoot.transform.GetChild(0), false); // under the SK-* model root
                var r = go.AddComponent<SkinnedMeshRenderer>();
                r.sharedMesh = mesh; r.sharedMaterials = smr.sharedMaterials;
                r.bones = bodyBones.Select(b => outBones.TryGetValue(b, out var t) ? t : outArm).ToArray();
                r.rootBone = outBones["root.x"]; r.updateWhenOffscreen = true;
                log.AppendLine($"Baked {smr.name}: {v.Length} verts, {sb.Length} source bones → game bones");
            }
            var prefab = PrefabUtility.SaveAsPrefabAsset(outRoot, $"{outDir}/{baseName}.prefab");
            Object.DestroyImmediate(outRoot);
            return new Result { prefab = prefab };
        }

        static Transform JointOf(Transform b, Dictionary<Transform, HumanBodyBones> h)
        {
            for (var p = b; p; p = p.parent) if (h.ContainsKey(p)) return p;
            return b;
        }

        static BoneWeight Merge(BoneWeight w, int[] remap)
        {
            var acc = new Dictionary<int, float>();
            void A(int i, float ww) { if (ww <= 0 || i >= remap.Length) return; var g = remap[i]; acc[g] = (acc.TryGetValue(g, out var x) ? x : 0) + ww; }
            A(w.boneIndex0, w.weight0); A(w.boneIndex1, w.weight1); A(w.boneIndex2, w.weight2); A(w.boneIndex3, w.weight3);
            var top = acc.OrderByDescending(k => k.Value).Take(4).ToArray();
            float sum = top.Sum(k => k.Value); if (sum <= 0) sum = 1;
            var r = new BoneWeight();
            if (top.Length > 0) { r.boneIndex0 = top[0].Key; r.weight0 = top[0].Value / sum; }
            if (top.Length > 1) { r.boneIndex1 = top[1].Key; r.weight1 = top[1].Value / sum; }
            if (top.Length > 2) { r.boneIndex2 = top[2].Key; r.weight2 = top[2].Value / sum; }
            if (top.Length > 3) { r.boneIndex3 = top[3].Key; r.weight3 = top[3].Value / sum; }
            return r;
        }

        /// <summary>Bone-parented props (glasses, hats) → single-bone skinned meshes so both rig modes handle them.</summary>
        static void ConvertStaticMeshes(GameObject src, string outDir, string baseName, StringBuilder log)
        {
            var smrs = src.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            var boneSet = new HashSet<Transform>(smrs.SelectMany(s => s.bones).Where(b => b));
            foreach (var mf in src.GetComponentsInChildren<MeshFilter>(true))
            {
                var mr = mf.GetComponent<MeshRenderer>(); if (!mr || !mf.sharedMesh) continue;
                Transform bone = null; for (var p = mf.transform.parent; p && !bone; p = p.parent) if (boneSet.Contains(p)) bone = p;
                if (!bone) continue;
                var mesh = Object.Instantiate(mf.sharedMesh); mesh.name = mf.sharedMesh.name + "_skinned";
                var toBone = bone.worldToLocalMatrix * mf.transform.localToWorldMatrix;
                var v = mesh.vertices; for (int i = 0; i < v.Length; i++) v[i] = toBone.MultiplyPoint3x4(v[i]);
                var n = mesh.normals; for (int i = 0; i < n.Length; i++) n[i] = toBone.MultiplyVector(n[i]).normalized;
                mesh.vertices = v; mesh.normals = n;
                mesh.boneWeights = Enumerable.Repeat(new BoneWeight { boneIndex0 = 0, weight0 = 1 }, v.Length).ToArray();
                mesh.bindposes = new[] { Matrix4x4.identity };
                Directory.CreateDirectory(outDir + "/" + baseName + "_Meshes");
                AssetDatabase.CreateAsset(mesh, $"{outDir}/{baseName}_Meshes/{mesh.name}.asset");
                var go = new GameObject(mf.name + "_Skinned"); go.transform.SetParent(src.transform, false);
                var r = go.AddComponent<SkinnedMeshRenderer>(); r.sharedMesh = mesh; r.sharedMaterials = mr.sharedMaterials; r.bones = new[] { bone }; r.rootBone = bone;
                // bindpose identity relative to bone: vertices are in bone space, mesh root = bone
                Object.DestroyImmediate(mr); Object.DestroyImmediate(mf);
                log.AppendLine($"Static mesh {go.name} → skinned to {bone.name}");
            }
        }
    }
}
