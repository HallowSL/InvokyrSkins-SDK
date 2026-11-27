using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace InvokyrSkinSDK.Editor
{
    /// <summary>Assets ▸ Invokyr ▸ Create Skin From Model. Guesses the character from the file name, decides between
    /// GameRig (bones already carry the game's names) and Humanoid retargeting, and maps renderers to parts.</summary>
    public static class IVAutoMapper
    {
        [MenuItem("Assets/Invokyr/Create Skin From Model", true)]
        static bool Validate() => Selection.activeObject is GameObject && AssetDatabase.Contains(Selection.activeObject);

        [MenuItem("Assets/Invokyr/Create Skin From Model", false, 10)]
        public static void CreateFromSelection()
        {
            var model = (GameObject)Selection.activeObject;
            var def = Create(model);
            Selection.activeObject = def;
            IVSkinCreatorWindow.Open(def);
        }

        public static IVSkinDefinition Create(GameObject model)
        {
            var path = AssetDatabase.GetAssetPath(model);
            var dir = Path.GetDirectoryName(path).Replace('\\', '/');
            var def = ScriptableObject.CreateInstance<IVSkinDefinition>();
            def.character = GuessCharacter(model.name);
            def.displayName = ObjectNames.NicifyVariableName(model.name);
            def.id = ("yourname." + def.character + "_" + model.name).ToLowerInvariant().Replace(' ', '_').Replace('-', '_');
            AssetDatabase.CreateAsset(def, AssetDatabase.GenerateUniqueAssetPath($"{dir}/{model.name}_IVSkin.asset"));

            var smrs = model.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            var gameBones = IVRigDatabase.BoneNames(def.character);
            var all = smrs.SelectMany(s => s.bones).Where(b => b).Select(b => b.name).Distinct().ToList();
            float match = all.Count == 0 ? 0 : all.Count(gameBones.Contains) / (float)all.Count;
            var anim = model.GetComponentInChildren<Animator>();
            bool humanoid = anim && anim.avatar && anim.avatar.isHuman;

            if (match >= 0.7f)
            {
                def.prefab = model; def.rigMode = IVRigMode.GameRig; def.mode = IVSkinMode.Outfit;
                MapParts(def);
                Debug.Log($"[InvokyrSkins] {model.name}: {match:P0} of the bones are {def.character}'s game bones → GameRig skin.");
            }
            else if (humanoid)
            {
                def.humanoidSource = model;
                Debug.Log($"[InvokyrSkins] {model.name}: bones aren't the game's ({match:P0}) but it's Humanoid → retargeting to {def.character}.");
                try { IVHumanoidRetargeter.Retarget(def); } catch (Exception e) { Debug.LogError("[InvokyrSkins] Retarget failed: " + e.Message); }
            }
            else
            {
                def.prefab = model;
                Debug.LogWarning($"[InvokyrSkins] {model.name}: only {match:P0} of the bones match {def.character}'s rig and it isn't Humanoid. Weight it to the game rig (Invokyr ▸ Reference Rigs) or set Rig ▸ Animation Type = Humanoid.");
                MapParts(def);
            }
            EditorUtility.SetDirty(def); AssetDatabase.SaveAssets();
            return def;
        }

        public static IVCharacter GuessCharacter(string name)
        {
            var l = name.ToLowerInvariant();
            foreach (IVCharacter c in Enum.GetValues(typeof(IVCharacter))) if (l.Contains(c.ToString().ToLowerInvariant())) return c;
            if (l.Contains("lilly")) return IVCharacter.Lily;
            if (l.Contains("female")) return IVCharacter.Red;
            return l.Contains("male") ? IVCharacter.Tank : IVCharacter.Red;
        }

        public static IVPart GuessPart(string n)
        {
            var l = n.ToLowerInvariant();
            if (l.Contains("hair")) return IVPart.Hair;
            if (l.Contains("glass") || l.Contains("goggle")) return IVPart.Glasses;
            if (l.Contains("teeth") || l.Contains("tongue") || l.Contains("mouth")) return IVPart.Mouth;
            if (l.Contains("eye") || l.Contains("brow") || l.Contains("lash")) return IVPart.Face;
            if (l.Contains("head") || l.Contains("face")) return IVPart.Head;
            if (l.Contains("hat") || l.Contains("helmet") || l.Contains("cap") || l.Contains("acc")) return IVPart.Accessory;
            return IVPart.Body;
        }

        public static void MapParts(IVSkinDefinition def)
        {
            if (!def.prefab) return;
            def.parts.Clear();
            foreach (var r in def.prefab.GetComponentsInChildren<Renderer>(true))
            {
                var p = GuessPart(r.name);
                var e = new IVPartEntry { renderer = r, part = p };
                for (int i = 0; i < r.sharedMaterials.Length; i++) e.materials.Add(new IVMaterialSlot { slot = i });
                def.parts.Add(e);
            }
            def.hideParts = def.parts.Select(p => p.part).Where(p => p != IVPart.Accessory).Distinct().ToList();
            EditorUtility.SetDirty(def);
        }
    }
}
