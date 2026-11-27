using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace InvokyrSkinSDK.Editor
{
    /// <summary>Reads Data/character_rigs.json (extracted from the game's WR_Player.* / LR_Player.Male prefabs)
    /// and rebuilds skeletons + Humanoid Avatars from the rest poses. No game meshes or textures are shipped.</summary>
    public static class IVRigDatabase
    {
        public const string Root = "Assets/InvokyrSkinSDK";
        public const string RigJson = Root + "/Data/character_rigs.json";

        [Serializable] public class Xf { public string name, path, parent; public float[] pos, rot, scl; }
        [Serializable] public class Rend { public string name, path, part, rootBone; public List<string> bones = new(); public List<string> materials = new(); public int materialCount, layer; public uint renderingLayerMask; }
        [Serializable] public class CharRig { public string character, gender, prefab, modelRoot, armature, animatorController; public int enumValue, boneCount; public List<Xf> transforms = new(); public List<Rend> renderers = new(); public List<string> anchors = new(); }
        [Serializable] public class RigFile { public string game, unityVersion, source; public List<CharRig> characters = new(); public CharRig localRig; }

        static RigFile _file;
        public static RigFile File
        {
            get
            {
                if (_file != null) return _file;
                var ta = AssetDatabase.LoadAssetAtPath<TextAsset>(RigJson);
                if (ta == null) throw new FileNotFoundException(RigJson + " missing - reimport the SDK Data folder.");
                _file = JsonUtility.FromJson<RigFile>(ta.text);
                return _file;
            }
        }
        public static void Reload() => _file = null;

        public static CharRig Get(IVCharacter c) => File.characters.First(x => x.character == c.ToString());
        public static CharRig Local => File.localRig;

        static readonly Dictionary<IVCharacter, HashSet<string>> _boneSets = new();
        /// <summary>Names of every bone the character's skinned renderers use.</summary>
        public static HashSet<string> BoneNames(IVCharacter c)
        {
            if (_boneSets.TryGetValue(c, out var s)) return s;
            var r = Get(c);
            s = new HashSet<string>(r.renderers.SelectMany(x => x.bones).Where(b => b != null));
            foreach (var t in r.transforms) if (t.path.Contains("/Armature")) s.Add(t.name); // anchors etc.
            return _boneSets[c] = s;
        }
        public static IEnumerable<string> RendererNames(IVCharacter c) => Get(c).renderers.Select(r => r.name);

        /// <summary>Rebuild the WR_Player.* hierarchy (all transforms, rest pose). Returns the root and a name map.</summary>
        public static GameObject BuildSkeleton(CharRig rig, out Dictionary<string, Transform> byName, Transform parent = null)
        {
            var root = new GameObject(rig.prefab.Replace(".prefab", "") + " (rebuilt)");
            if (parent) root.transform.SetParent(parent, false);
            var byPath = new Dictionary<string, Transform> { [""] = root.transform };
            byName = new Dictionary<string, Transform>();
            foreach (var x in rig.transforms)
            {
                if (string.IsNullOrEmpty(x.path)) continue;
                if (x.name.StartsWith("SM_") && !x.path.Contains("Armature")) continue; // renderer objects: no meshes shipped
                var p = byPath.TryGetValue(x.parent ?? "", out var pt) ? pt : root.transform;
                var t = new GameObject(x.name).transform;
                t.SetParent(p, false);
                t.localPosition = IVArr.V(x.pos); t.localRotation = IVArr.Q(x.rot); t.localScale = x.scl != null && x.scl.Length == 3 ? IVArr.V(x.scl) : Vector3.one;
                byPath[x.path] = t;
                if (!byName.ContainsKey(x.name)) byName[x.name] = t;
            }
            return root;
        }

        public static Transform ArmatureOf(GameObject rebuilt) => rebuilt.transform.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Armature");

        /// <summary>Humanoid Avatar for a rebuilt game skeleton (Hips=root.x, Spine=spine_01.x, ... see IVHumanoidMap).</summary>
        public static Avatar BuildAvatar(GameObject rebuilt, Dictionary<string, Transform> byName)
        {
            var human = new List<HumanBone>();
            foreach (var kv in IVHumanoidMap.GameBones)
            {
                if (!byName.ContainsKey(kv.Value)) continue;
                human.Add(new HumanBone { humanName = HumanTrait.BoneName[(int)kv.Key], boneName = kv.Value, limit = new HumanLimit { useDefaultValues = true } });
            }
            var skel = rebuilt.GetComponentsInChildren<Transform>(true)
                .Select(t => new SkeletonBone { name = t.name, position = t.localPosition, rotation = t.localRotation, scale = t.localScale }).ToArray();
            var hd = new HumanDescription { human = human.ToArray(), skeleton = skel, upperArmTwist = 0.5f, lowerArmTwist = 0.5f, upperLegTwist = 0.5f, lowerLegTwist = 0.5f, armStretch = 0.05f, legStretch = 0.05f, feetSpacing = 0, hasTranslationDoF = false };
            var av = AvatarBuilder.BuildHumanAvatar(rebuilt, hd);
            av.name = rebuilt.name + " Avatar";
            if (!av.isValid || !av.isHuman) Debug.LogError("[InvokyrSkins] Could not build a Humanoid avatar for " + rebuilt.name);
            return av;
        }

        public static float HeadHeight(Dictionary<string, Transform> b, Transform root) => b.TryGetValue("head.x", out var h) ? root.InverseTransformPoint(h.position).y : 1.6f;
        public static float HipHeight(Dictionary<string, Transform> b, Transform root) => b.TryGetValue("root.x", out var h) ? root.InverseTransformPoint(h.position).y : 0.9f;

        /// <summary>Import a dump written by the plugin (Developer.DumpGameData) into character_rigs.json.</summary>
        public static int ImportDump(string dumpDir)
        {
            var file = File; int n = 0;
            foreach (var f in Directory.GetFiles(dumpDir, "rig_*.json"))
            {
                var j = System.IO.File.ReadAllText(f);
                var d = JsonUtility.FromJson<DumpRig>(j);
                var ex = file.characters.FirstOrDefault(c => c.character == d.character);
                if (ex == null) continue;
                ex.transforms = d.transforms.Select(t => new Xf { name = t.name, path = t.path, parent = t.parent ?? "", pos = t.pos, rot = t.rot, scl = t.scl }).ToList();
                ex.renderers = d.renderers.Select(r => new Rend { name = r.name, path = r.path, part = r.part, rootBone = r.rootBone, bones = r.bones, materialCount = r.materials?.Count ?? 0, layer = r.layer, renderingLayerMask = r.renderingLayerMask }).ToList();
                n++;
            }
            System.IO.File.WriteAllText(RigJson, JsonUtility.ToJson(file, true));
            AssetDatabase.ImportAsset(RigJson); Reload(); _boneSets.Clear();
            return n;
        }
        [Serializable] class DumpRig { public string character; public List<Xf> transforms = new(); public List<DumpRend> renderers = new(); }
        [Serializable] class DumpRend { public string name, path, part, rootBone; public List<string> bones = new(); public List<DumpMat> materials = new(); public int layer; public uint renderingLayerMask; }
        [Serializable] class DumpMat { public string name, shader; }
    }

    public static class IVHumanoidMap
    {
        /// <summary>Game (Auto-Rig Pro) bone for each Humanoid bone - same for all eight characters.</summary>
        public static readonly Dictionary<HumanBodyBones, string> GameBones = new()
        {
            [HumanBodyBones.Hips] = "root.x", [HumanBodyBones.Spine] = "spine_01.x", [HumanBodyBones.Chest] = "spine_03.x", [HumanBodyBones.UpperChest] = "spine_05.x",
            [HumanBodyBones.Neck] = "neck.x", [HumanBodyBones.Head] = "head.x",
            [HumanBodyBones.LeftShoulder] = "shoulder.l", [HumanBodyBones.LeftUpperArm] = "arm_stretch.l", [HumanBodyBones.LeftLowerArm] = "forearm_stretch.l", [HumanBodyBones.LeftHand] = "hand.l",
            [HumanBodyBones.RightShoulder] = "shoulder.r", [HumanBodyBones.RightUpperArm] = "arm_stretch.r", [HumanBodyBones.RightLowerArm] = "forearm_stretch.r", [HumanBodyBones.RightHand] = "hand.r",
            [HumanBodyBones.LeftUpperLeg] = "thigh_stretch.l", [HumanBodyBones.LeftLowerLeg] = "leg_stretch.l", [HumanBodyBones.LeftFoot] = "foot.l", [HumanBodyBones.LeftToes] = "toes_01.l",
            [HumanBodyBones.RightUpperLeg] = "thigh_stretch.r", [HumanBodyBones.RightLowerLeg] = "leg_stretch.r", [HumanBodyBones.RightFoot] = "foot.r", [HumanBodyBones.RightToes] = "toes_01.r",
            [HumanBodyBones.LeftThumbProximal] = "thumb1.l", [HumanBodyBones.LeftThumbIntermediate] = "thumb2.l", [HumanBodyBones.LeftThumbDistal] = "thumb3.l",
            [HumanBodyBones.LeftIndexProximal] = "index1.l", [HumanBodyBones.LeftIndexIntermediate] = "index2.l", [HumanBodyBones.LeftIndexDistal] = "index3.l",
            [HumanBodyBones.LeftMiddleProximal] = "middle1.l", [HumanBodyBones.LeftMiddleIntermediate] = "middle2.l", [HumanBodyBones.LeftMiddleDistal] = "middle3.l",
            [HumanBodyBones.LeftRingProximal] = "ring1.l", [HumanBodyBones.LeftRingIntermediate] = "ring2.l", [HumanBodyBones.LeftRingDistal] = "ring3.l",
            [HumanBodyBones.LeftLittleProximal] = "pinky1.l", [HumanBodyBones.LeftLittleIntermediate] = "pinky2.l", [HumanBodyBones.LeftLittleDistal] = "pinky3.l",
            [HumanBodyBones.RightThumbProximal] = "thumb1.r", [HumanBodyBones.RightThumbIntermediate] = "thumb2.r", [HumanBodyBones.RightThumbDistal] = "thumb3.r",
            [HumanBodyBones.RightIndexProximal] = "index1.r", [HumanBodyBones.RightIndexIntermediate] = "index2.r", [HumanBodyBones.RightIndexDistal] = "index3.r",
            [HumanBodyBones.RightMiddleProximal] = "middle1.r", [HumanBodyBones.RightMiddleIntermediate] = "middle2.r", [HumanBodyBones.RightMiddleDistal] = "middle3.r",
            [HumanBodyBones.RightRingProximal] = "ring1.r", [HumanBodyBones.RightRingIntermediate] = "ring2.r", [HumanBodyBones.RightRingDistal] = "ring3.r",
            [HumanBodyBones.RightLittleProximal] = "pinky1.r", [HumanBodyBones.RightLittleIntermediate] = "pinky2.r", [HumanBodyBones.RightLittleDistal] = "pinky3.r",
        };

        /// <summary>Bone → child pairs used by the direction pass (parents first).</summary>
        public static readonly (HumanBodyBones a, HumanBodyBones b)[] Directions =
        {
            (HumanBodyBones.Spine, HumanBodyBones.Chest), (HumanBodyBones.Chest, HumanBodyBones.UpperChest), (HumanBodyBones.UpperChest, HumanBodyBones.Neck), (HumanBodyBones.Neck, HumanBodyBones.Head),
            (HumanBodyBones.LeftShoulder, HumanBodyBones.LeftUpperArm), (HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm), (HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand),
            (HumanBodyBones.RightShoulder, HumanBodyBones.RightUpperArm), (HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm), (HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand),
            (HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg), (HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot), (HumanBodyBones.LeftFoot, HumanBodyBones.LeftToes),
            (HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg), (HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot), (HumanBodyBones.RightFoot, HumanBodyBones.RightToes),
            (HumanBodyBones.LeftIndexProximal, HumanBodyBones.LeftIndexIntermediate), (HumanBodyBones.LeftIndexIntermediate, HumanBodyBones.LeftIndexDistal),
            (HumanBodyBones.LeftMiddleProximal, HumanBodyBones.LeftMiddleIntermediate), (HumanBodyBones.LeftMiddleIntermediate, HumanBodyBones.LeftMiddleDistal),
            (HumanBodyBones.LeftRingProximal, HumanBodyBones.LeftRingIntermediate), (HumanBodyBones.LeftRingIntermediate, HumanBodyBones.LeftRingDistal),
            (HumanBodyBones.LeftLittleProximal, HumanBodyBones.LeftLittleIntermediate), (HumanBodyBones.LeftLittleIntermediate, HumanBodyBones.LeftLittleDistal),
            (HumanBodyBones.LeftThumbProximal, HumanBodyBones.LeftThumbIntermediate), (HumanBodyBones.LeftThumbIntermediate, HumanBodyBones.LeftThumbDistal),
            (HumanBodyBones.RightIndexProximal, HumanBodyBones.RightIndexIntermediate), (HumanBodyBones.RightIndexIntermediate, HumanBodyBones.RightIndexDistal),
            (HumanBodyBones.RightMiddleProximal, HumanBodyBones.RightMiddleIntermediate), (HumanBodyBones.RightMiddleIntermediate, HumanBodyBones.RightMiddleDistal),
            (HumanBodyBones.RightRingProximal, HumanBodyBones.RightRingIntermediate), (HumanBodyBones.RightRingIntermediate, HumanBodyBones.RightRingDistal),
            (HumanBodyBones.RightLittleProximal, HumanBodyBones.RightLittleIntermediate), (HumanBodyBones.RightLittleIntermediate, HumanBodyBones.RightLittleDistal),
            (HumanBodyBones.RightThumbProximal, HumanBodyBones.RightThumbIntermediate), (HumanBodyBones.RightThumbIntermediate, HumanBodyBones.RightThumbDistal),
        };

        public static readonly (string name, HumanBodyBones prox, HumanBodyBones inter, HumanBodyBones dist)[] Fingers =
        {
            ("Left Thumb", HumanBodyBones.LeftThumbProximal, HumanBodyBones.LeftThumbIntermediate, HumanBodyBones.LeftThumbDistal),
            ("Left Index", HumanBodyBones.LeftIndexProximal, HumanBodyBones.LeftIndexIntermediate, HumanBodyBones.LeftIndexDistal),
            ("Left Middle", HumanBodyBones.LeftMiddleProximal, HumanBodyBones.LeftMiddleIntermediate, HumanBodyBones.LeftMiddleDistal),
            ("Left Ring", HumanBodyBones.LeftRingProximal, HumanBodyBones.LeftRingIntermediate, HumanBodyBones.LeftRingDistal),
            ("Left Little", HumanBodyBones.LeftLittleProximal, HumanBodyBones.LeftLittleIntermediate, HumanBodyBones.LeftLittleDistal),
            ("Right Thumb", HumanBodyBones.RightThumbProximal, HumanBodyBones.RightThumbIntermediate, HumanBodyBones.RightThumbDistal),
            ("Right Index", HumanBodyBones.RightIndexProximal, HumanBodyBones.RightIndexIntermediate, HumanBodyBones.RightIndexDistal),
            ("Right Middle", HumanBodyBones.RightMiddleProximal, HumanBodyBones.RightMiddleIntermediate, HumanBodyBones.RightMiddleDistal),
            ("Right Ring", HumanBodyBones.RightRingProximal, HumanBodyBones.RightRingIntermediate, HumanBodyBones.RightRingDistal),
            ("Right Little", HumanBodyBones.RightLittleProximal, HumanBodyBones.RightLittleIntermediate, HumanBodyBones.RightLittleDistal),
        };
    }
}
