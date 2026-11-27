using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace InvokyrSkinSDK.Editor
{
    /// <summary>Invokyr ▸ Skin Creator: edit, validate, preview, retarget, render portrait, build, install, package.</summary>
    public class IVSkinCreatorWindow : EditorWindow
    {
        IVSkinDefinition _def;
        IVSkinPack _pack;
        UnityEditor.Editor _inspector;
        Vector2 _scroll;
        List<IVValidator.Msg> _msgs = new();
        string _jiggleSearch = "hair,tail,ear,breast,skirt,cape,tie";

        [MenuItem("Invokyr/Skin Creator", false, 0)]
        public static void ShowWindow() => GetWindow<IVSkinCreatorWindow>("Invokyr Skin Creator");
        public static void Open(IVSkinDefinition d) { var w = GetWindow<IVSkinCreatorWindow>("Invokyr Skin Creator"); w._def = d; w._inspector = null; }

        void OnGUI()
        {
            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            EditorGUILayout.LabelField("Invokyr skins - Unity 6000.3.14f1 / URP / BepInEx 6 IL2CPP", EditorStyles.miniBoldLabel);
            IVBundleBuilder.GameDir = EditorGUILayout.TextField("Game folder", IVBundleBuilder.GameDir);
            var nd = (IVSkinDefinition)EditorGUILayout.ObjectField("Skin", _def, typeof(IVSkinDefinition), false);
            if (nd != _def) { _def = nd; _inspector = null; _msgs.Clear(); }
            _pack = (IVSkinPack)EditorGUILayout.ObjectField("Skin Pack (optional)", _pack, typeof(IVSkinPack), false);

            if (!_def)
            {
                EditorGUILayout.HelpBox("Select a model and use Assets ▸ Invokyr ▸ Create Skin From Model, or pick an IVSkinDefinition.", MessageType.Info);
                if (GUILayout.Button("New empty skin definition")) { var d = CreateInstance<IVSkinDefinition>(); AssetDatabase.CreateAsset(d, AssetDatabase.GenerateUniqueAssetPath("Assets/NewIVSkin.asset")); _def = d; }
                EditorGUILayout.EndScrollView(); return;
            }

            if (_inspector == null || _inspector.target != _def) _inspector = UnityEditor.Editor.CreateEditor(_def);
            _inspector.OnInspectorGUI();

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Humanoid", EditorStyles.boldLabel);
            using (new EditorGUI.DisabledScope(!_def.humanoidSource))
                if (GUILayout.Button($"Retarget Humanoid → {_def.character} game rig ({_def.retarget.rigMode})"))
                    Try(() => { var r = IVHumanoidRetargeter.Retarget(_def); _inspector = null; ShowNotification(new GUIContent("Retargeted - see console log")); });
            EditorGUILayout.BeginHorizontal();
            _jiggleSearch = EditorGUILayout.TextField(_jiggleSearch);
            if (GUILayout.Button("Find Jiggle Bones", GUILayout.Width(140))) FindJiggle();
            EditorGUILayout.EndHorizontal();
            if (GUILayout.Button("Apply jiggle presets")) { foreach (var j in _def.retarget.jiggleChains) j.ApplyPreset(); EditorUtility.SetDirty(_def); }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Check & preview", EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Validate")) _msgs = IVValidator.Validate(_def);
            if (GUILayout.Button("Preview in Workbench")) Try(() => IVWorkbenchUtil.Open(_def));
            if (GUILayout.Button("Render Portrait")) Try(() => { var wb = IVWorkbenchUtil.Open(_def); IVPortraitRenderer.Render(_def, wb); });
            EditorGUILayout.EndHorizontal();
            if (GUILayout.Button("Edit Held Items in Scene")) Try(() => { IVWorkbenchUtil.Open(_def); SceneView.lastActiveSceneView?.Focus(); IVHeldItemsTool.Active = _def; });
            foreach (var m in _msgs) EditorGUILayout.HelpBox(m.text, m.sev == IVValidator.Sev.Error ? MessageType.Error : m.sev == IVValidator.Sev.Warning ? MessageType.Warning : MessageType.Info);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Build", EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Build")) Try(() => Build());
            if (GUILayout.Button("Build & Install")) Try(() => IVBundleBuilder.Install(Build()));
            if (GUILayout.Button("Build Thunderstore Zip")) Try(() => { var p = Build(); IVThunderstorePackager.Package(p, _pack ? _pack.displayName : _def.displayName, _pack ? _pack.version : _def.version, _pack ? _pack.description : _def.description, string.IsNullOrEmpty(_def.author) ? "yourname" : _def.author, _def.portrait); });
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Game data", EditorStyles.boldLabel);
            if (GUILayout.Button("Import Rig Data From Game Dump (BepInEx/InvokyrSkins_Dump)"))
                Try(() => { var n = IVRigDatabase.ImportDump(System.IO.Path.Combine(IVBundleBuilder.GameDir, "BepInEx", "InvokyrSkins_Dump")); ShowNotification(new GUIContent($"Imported {n} rig(s)")); });
            EditorGUILayout.EndScrollView();
        }

        string Build() => _pack ? IVBundleBuilder.Build(_pack) : IVBundleBuilder.Build(_def);

        void FindJiggle()
        {
            var root = _def.humanoidSource ? _def.humanoidSource : _def.prefab;
            if (!root) return;
            var keys = _jiggleSearch.Split(',').Select(s => s.Trim().ToLowerInvariant()).Where(s => s.Length > 0).ToArray();
            var anim = root.GetComponentInChildren<Animator>();
            var human = new HashSet<Transform>();
            if (anim && anim.isHuman) foreach (HumanBodyBones b in Enum.GetValues(typeof(HumanBodyBones))) if (b != HumanBodyBones.LastBone && anim.GetBoneTransform(b)) human.Add(anim.GetBoneTransform(b));
            int n = 0;
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
            {
                if (human.Contains(t) || t.childCount == 0) continue;
                var l = t.name.ToLowerInvariant();
                if (!keys.Any(l.Contains)) continue;
                if (t.parent && keys.Any(t.parent.name.ToLowerInvariant().Contains)) continue; // only chain roots
                if (_def.retarget.jiggleChains.Any(j => j.rootBone == t.name)) continue;
                var c = new IVJiggleChain { rootBone = t.name, preset = l.Contains("tail") ? IVJigglePreset.Floppy : l.Contains("breast") ? IVJigglePreset.Bouncy : IVJigglePreset.Soft };
                c.ApplyPreset(); _def.retarget.jiggleChains.Add(c); n++;
            }
            EditorUtility.SetDirty(_def);
            ShowNotification(new GUIContent($"Added {n} jiggle chain(s)"));
        }

        void Try(Action a)
        {
            try { a(); }
            catch (Exception e) { Debug.LogException(e); EditorUtility.DisplayDialog("Invokyr Skins", e.Message, "OK"); }
        }
    }

    /// <summary>Scene handles for held-item offsets (W/E switch move/rotate as usual).</summary>
    [InitializeOnLoad]
    static class IVHeldItemsTool
    {
        public static IVSkinDefinition Active;
        static IVHeldItemsTool() => SceneView.duringSceneGui += OnScene;
        static void OnScene(SceneView sv)
        {
            if (!Active) return;
            var wb = UnityEngine.Object.FindFirstObjectByType<IVSkinWorkbench>();
            if (!wb || !wb.gameRig) return;
            var bones = wb.gameRig.GetComponentsInChildren<Transform>().GroupBy(t => t.name).ToDictionary(g => g.Key, g => g.First());
            Handles.BeginGUI(); GUILayout.BeginArea(new Rect(10, 10, 260, 80), "Held items", GUI.skin.window);
            if (GUILayout.Button("Done")) Active = null;
            GUILayout.EndArea(); Handles.EndGUI();
            if (!Active) return;
            foreach (var h in Active.heldItems)
            {
                if (!bones.TryGetValue(h.target, out var t) || !t.parent) continue;
                Handles.color = Color.yellow;
                Handles.DrawWireCube(t.position, new Vector3(0.06f, 0.09f, 0.002f));
                EditorGUI.BeginChangeCheck();
                var pos = Tools.current == Tool.Rotate ? t.position : Handles.PositionHandle(t.position, t.rotation);
                var rot = Tools.current == Tool.Rotate ? Handles.RotationHandle(t.rotation, t.position) : t.rotation;
                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(Active, "Held item");
                    // the workbench applied: local = base + offset, localRot = baseRot * Euler(offset)
                    var basePos = t.localPosition - h.position;
                    var baseRot = t.localRotation * Quaternion.Inverse(Quaternion.Euler(h.rotation));
                    t.position = pos; t.rotation = rot;
                    h.position = t.localPosition - basePos;
                    h.rotation = (Quaternion.Inverse(baseRot) * t.localRotation).eulerAngles;
                    EditorUtility.SetDirty(Active);
                }
                Handles.Label(t.position, h.target);
            }
        }
    }
}
