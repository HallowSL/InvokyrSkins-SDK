using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace InvokyrSkinSDK.Editor
{
    /// <summary>Builds/refreshes Scenes/IVSkinWorkbench.unity: light, preview + portrait cameras, the rebuilt game
    /// skeleton with a Humanoid Animator (for the Pose Test) and the skin bound exactly like the plugin does it.</summary>
    public static class IVWorkbenchUtil
    {
        const string ScenePath = IVRigDatabase.Root + "/Scenes/IVSkinWorkbench.unity";

        public static IVSkinWorkbench Open(IVSkinDefinition def)
        {
            if (EditorSceneManager.GetActiveScene().path != ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return null;
                if (File.Exists(ScenePath)) EditorSceneManager.OpenScene(ScenePath);
                else
                {
                    var sc = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                    var l = new GameObject("Directional Light").AddComponent<Light>(); l.type = LightType.Directional; l.transform.rotation = Quaternion.Euler(40, 150, 0);
                    var cam = new GameObject("Portrait Camera").AddComponent<Camera>(); cam.transform.position = new Vector3(0, 1.55f, 1.1f); cam.transform.rotation = Quaternion.Euler(5, 180, 0); cam.fieldOfView = 30; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0, 0, 0, 0);
                    var wb = new GameObject("Workbench").AddComponent<IVSkinWorkbench>(); wb.portraitCamera = cam;
                    Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
                    EditorSceneManager.SaveScene(sc, ScenePath);
                }
            }
            var bench = Object.FindFirstObjectByType<IVSkinWorkbench>() ?? new GameObject("Workbench").AddComponent<IVSkinWorkbench>();
            Refresh(bench, def);
            Selection.activeObject = bench;
            return bench;
        }

        public static void Refresh(IVSkinWorkbench wb, IVSkinDefinition def)
        {
            if (wb.gameRig) Object.DestroyImmediate(wb.gameRig.gameObject);
            if (wb.skinInstance) Object.DestroyImmediate(wb.skinInstance);
            wb.skin = def;
            var rig = IVRigDatabase.Get(def.character);
            var go = IVRigDatabase.BuildSkeleton(rig, out var bones, wb.transform);
            go.hideFlags = HideFlags.DontSave;
            wb.gameRig = go.transform;
            var anim = go.AddComponent<Animator>();
            anim.avatar = IVRigDatabase.BuildAvatar(go, bones);
            anim.avatar.hideFlags = HideFlags.DontSave;
            wb.gameAnimator = anim;
            if (!def.prefab) return;
            var model = go.transform.GetChild(0);
            var inst = (GameObject)Object.Instantiate(def.prefab, model, false);
            inst.name = "IVSkin_" + def.id; inst.hideFlags = HideFlags.DontSave;
            wb.skinInstance = inst;
            if (def.rigMode == IVRigMode.GameRig)
            {
                foreach (var r in inst.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                {
                    r.bones = r.bones.Select(b => { for (var p = b; p; p = p.parent) if (bones.TryGetValue(p.name, out var t)) return t; return model; }).ToArray();
                    if (r.rootBone && bones.TryGetValue(r.rootBone.name, out var rb)) r.rootBone = rb;
                }
                wb.SetSolver(null);
            }
            else if (def.followRig) wb.SetSolver(new IVFollowSolver(inst.transform, bones, def.followRig.data));
            foreach (var h in def.heldItems)
                if (bones.TryGetValue(h.target, out var t)) { t.localPosition += h.position; t.localRotation *= Quaternion.Euler(h.rotation); t.localScale = Vector3.Scale(t.localScale, h.scale); }
        }
    }

    public static class IVPortraitRenderer
    {
        /// <summary>Renders the Workbench portrait camera into a square PNG next to the definition and assigns it.
        /// The lobby portrait material samples _BaseMap; the in-game texture size (T_&lt;Name&gt;_PortraitV2) was not
        /// extracted - 512×512 is the SDK default.</summary>
        public static Texture2D Render(IVSkinDefinition def, IVSkinWorkbench wb, int size = 512)
        {
            var cam = wb.portraitCamera; if (!cam) throw new System.Exception("Workbench has no portrait camera.");
            var rt = new RenderTexture(size, size, 24, RenderTextureFormat.ARGB32);
            var prev = cam.targetTexture; cam.targetTexture = rt; cam.Render(); cam.targetTexture = prev;
            RenderTexture.active = rt;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false); tex.ReadPixels(new Rect(0, 0, size, size), 0, 0); tex.Apply();
            RenderTexture.active = null; rt.Release();
            var path = Path.GetDirectoryName(AssetDatabase.GetAssetPath(def)) + $"/{def.id}_portrait.png";
            File.WriteAllBytes(path, tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);
            var imp = (TextureImporter)AssetImporter.GetAtPath(path); imp.textureType = TextureImporterType.Default; imp.alphaIsTransparency = true; imp.mipmapEnabled = false; imp.SaveAndReimport();
            def.portrait = AssetDatabase.LoadAssetAtPath<Texture2D>(path); EditorUtility.SetDirty(def);
            return def.portrait;
        }
    }

    public static class IVReferenceRigs
    {
        [MenuItem("Invokyr/Reference Rigs (skeleton prefabs + Avatars)", false, 30)]
        public static void Export()
        {
            var dir = IVRigDatabase.Root + "/ReferenceRigs"; Directory.CreateDirectory(dir);
            var fbx = System.Type.GetType("UnityEditor.Formats.Fbx.Exporter.ModelExporter, Unity.Formats.Fbx.Editor");
            var all = IVRigDatabase.File.characters.Append(IVRigDatabase.Local).ToList();
            foreach (var rig in all)
            {
                var go = IVRigDatabase.BuildSkeleton(rig, out var bones);
                go.name = rig.character + "_Rig";
                if (rig != IVRigDatabase.Local)
                {
                    var av = IVRigDatabase.BuildAvatar(go, bones);
                    AssetDatabase.CreateAsset(av, $"{dir}/{rig.character}_Avatar.asset");
                    go.AddComponent<Animator>().avatar = av;
                }
                PrefabUtility.SaveAsPrefabAsset(go, $"{dir}/{go.name}.prefab");
                if (fbx != null) fbx.GetMethod("ExportObject", new[] { typeof(string), typeof(Object) })?.Invoke(null, new object[] { Path.GetFullPath($"{dir}/{go.name}.fbx"), go });
                Object.DestroyImmediate(go);
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"[InvokyrSkins] Reference rigs written to {dir}" + (fbx == null ? " (install com.unity.formats.fbx for FBX copies)" : " (+FBX)"));
        }

        [MenuItem("Invokyr/Create Test Humanoid Clip", false, 31)]
        public static void TestClip()
        {
            // rest, hold item in front, raise hands, crouch-ish, walk - muscle space so it plays on any Humanoid
            var clip = new AnimationClip { name = "IV_PoseTest", frameRate = 30 };
            var names = HumanTrait.MuscleName;
            int I(string n) => System.Array.IndexOf(names, n);
            var keys = new Dictionary<int, AnimationCurve>();
            void K(float t, string muscle, float v) { int i = I(muscle); if (i < 0) return; if (!keys.TryGetValue(i, out var c)) keys[i] = c = new AnimationCurve(); c.AddKey(t, v); }
            foreach (var side in new[] { "Left", "Right" })
            {
                K(0, $"{side} Arm Down-Up", -0.6f); K(1, $"{side} Arm Down-Up", 0.4f); K(2, $"{side} Arm Down-Up", 1f); K(3, $"{side} Arm Down-Up", -0.6f); K(4, $"{side} Arm Down-Up", -0.6f);
                K(0, $"{side} Arm Front-Back", 0); K(1, $"{side} Arm Front-Back", 0.7f); K(2, $"{side} Arm Front-Back", 0.2f); K(3, $"{side} Arm Front-Back", 0); K(4, $"{side} Arm Front-Back", side == "Left" ? 0.4f : -0.4f);
                K(0, $"{side} Forearm Stretch", 1); K(1, $"{side} Forearm Stretch", 0.2f); K(2, $"{side} Forearm Stretch", 1); K(3, $"{side} Forearm Stretch", 1); K(4, $"{side} Forearm Stretch", 0.6f);
                K(0, $"{side} Upper Leg Front-Back", 0); K(3, $"{side} Upper Leg Front-Back", 0.6f); K(4, $"{side} Upper Leg Front-Back", side == "Left" ? -0.4f : 0.4f);
                K(0, $"{side} Lower Leg Stretch", 1); K(3, $"{side} Lower Leg Stretch", -0.2f); K(4, $"{side} Lower Leg Stretch", 0.6f);
            }
            foreach (var kv in keys) AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Animator), names[kv.Key]), kv.Value);
            var path = IVRigDatabase.Root + "/IV_PoseTest.anim";
            AssetDatabase.CreateAsset(clip, path); AssetDatabase.SaveAssets();
            Selection.activeObject = clip;
            Debug.Log("[InvokyrSkins] Test clip: rest (0s), hold in front (1s), hands up (2s), crouch (3s), walk (4s) → " + path);
        }
    }
}
