using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace InvokyrSkinSDK.Editor
{
    /// <summary>Writes the .ivskin manifest(s) + follow-rig JSON as TextAssets and builds one AssetBundle
    /// (StandaloneWindows64, LZ4) named &lt;id&gt;.ivskin. Build &amp; Install copies it to
    /// &lt;GameDir&gt;/BepInEx/plugins/InvokyrSkins_Custom/.</summary>
    public static class IVBundleBuilder
    {
        public const string GameDirPref = "InvokyrSkins.GameDir";
        public static string GameDir { get => EditorPrefs.GetString(GameDirPref, @"D:\SteamGames\steamapps\common\Invokyr"); set => EditorPrefs.SetString(GameDirPref, value); }
        public static string OutDir => Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Builds"));
        const string Staging = IVRigDatabase.Root + "/_Build";

        public static string Build(IVSkinDefinition def) => Build(def.BundleFileName, new[] { def });
        public static string Build(IVSkinPack pack) => Build(pack.BundleFileName, pack.skins.Where(s => s).ToArray());

        public static string Build(string bundleName, IVSkinDefinition[] skins)
        {
            foreach (var s in skins)
            {
                var errs = IVValidator.Validate(s).Where(m => m.sev == IVValidator.Sev.Error).ToList();
                if (errs.Count > 0) throw new Exception($"{s.id}: fix validation errors first:\n" + string.Join("\n", errs));
            }
            Directory.CreateDirectory(Staging);
            var assets = new List<string>();
            foreach (var s in skins)
            {
                var dir = $"{Staging}/{s.id}";
                Directory.CreateDirectory(dir);
                string followName = null;
                if (s.rigMode == IVRigMode.FollowRig && s.followRig)
                {
                    followName = s.prefab.name + "_followrig";
                    File.WriteAllText($"{dir}/{followName}.txt", s.followRig.ToJson());
                    assets.Add($"{dir}/{followName}.txt");
                }
                File.WriteAllText($"{dir}/{s.id}.ivskin.txt", ManifestJson(s, followName));
                assets.Add($"{dir}/{s.id}.ivskin.txt");
                assets.Add(AssetDatabase.GetAssetPath(s.prefab));
                if (s.portrait) assets.Add(AssetDatabase.GetAssetPath(s.portrait));
                if (s.firstPersonPrefab) assets.Add(AssetDatabase.GetAssetPath(s.firstPersonPrefab));
                foreach (var m in AllSlots(s).SelectMany(x => x.clothVariants.Select(v => v.material).Append(x.material)).Where(m => m))
                    assets.Add(AssetDatabase.GetAssetPath(m));
            }
            AssetDatabase.Refresh();
            Directory.CreateDirectory(OutDir);
            var build = new AssetBundleBuild { assetBundleName = bundleName.ToLowerInvariant(), assetNames = assets.Distinct().ToArray() };
            var man = BuildPipeline.BuildAssetBundles(OutDir, new[] { build }, BuildAssetBundleOptions.ChunkBasedCompression | BuildAssetBundleOptions.StrictMode, BuildTarget.StandaloneWindows64);
            if (man == null) throw new Exception("BuildAssetBundles failed - see the console.");
            var path = Path.Combine(OutDir, build.assetBundleName);
            Debug.Log($"[InvokyrSkins] Built {path} ({new FileInfo(path).Length / 1024} KB, {skins.Length} skin(s))");
            return path;
        }

        public static string Install(string bundlePath)
        {
            var dst = Path.Combine(GameDir, "BepInEx", "plugins", "InvokyrSkins_Custom");
            if (!Directory.Exists(Path.Combine(GameDir, "BepInEx"))) throw new Exception($"BepInEx not found in {GameDir} - install BepInEx 6 IL2CPP first or set the game folder.");
            Directory.CreateDirectory(dst);
            var to = Path.Combine(dst, Path.GetFileName(bundlePath));
            File.Copy(bundlePath, to, true);
            Debug.Log("[InvokyrSkins] Installed " + to);
            return to;
        }

        static IEnumerable<IVMaterialSlot> AllSlots(IVSkinDefinition s) => s.parts.SelectMany(p => p.materials).Concat(s.firstPersonMaterials);

        // ------------------------------------------------------------------ manifest
        public static string ManifestJson(IVSkinDefinition s, string followName)
        {
            var j = new J();
            j.Begin();
            j.P("formatVersion", 1); j.P("id", s.id); j.P("name", s.displayName); j.P("description", s.description ?? ""); j.P("author", s.author ?? ""); j.P("version", s.version);
            j.P("character", s.character.ToString()); j.Arr("alsoFor", s.alsoFor.Select(a => a.ToString()));
            j.P("mode", s.mode.ToString()); j.P("rigMode", s.rigMode.ToString()); j.P("prefab", s.prefab.name);
            if (followName != null) j.P("followRig", followName);
            j.Arr("hideParts", s.hideParts.Select(p => p.ToString())); j.Arr("hideRenderers", s.hideRenderers); j.Arr("keepRenderers", s.keepRenderers);
            j.Key("parts"); j.OpenArr();
            foreach (var p in s.parts.Where(p => p.renderer))
            {
                j.Begin(); j.P("renderer", p.renderer.name); j.P("part", p.part.ToString());
                if (!string.IsNullOrEmpty(p.mirrorFrom)) j.P("mirrorFrom", p.mirrorFrom);
                Mats(j, p.materials); j.End();
            }
            j.CloseArr();
            if (s.portrait) j.P("portrait", s.portrait.name);
            if (s.firstPersonPrefab)
            {
                j.Key("firstPerson"); j.Begin(); j.P("prefab", s.firstPersonPrefab.name); j.P("hideArms", s.hideFirstPersonArms); Mats(j, s.firstPersonMaterials); j.End();
            }
            j.Key("heldItems"); j.OpenArr();
            foreach (var h in s.heldItems) { j.Begin(); j.P("target", h.target); j.V("position", h.position); j.V("rotation", h.rotation); j.V("scale", h.scale); j.End(); }
            j.CloseArr();
            j.P("hideGameHeadGear", s.hideGameHeadGear);
            j.End();
            return j.ToString();
        }

        static void Mats(J j, List<IVMaterialSlot> mats)
        {
            j.Key("materials"); j.OpenArr();
            foreach (var m in mats)
            {
                j.Begin(); j.P("slot", m.slot);
                if (m.material) j.P("material", m.material.name);
                var sh = IVCharacters.ShaderName(m.shader, m.customShader);
                if (!string.IsNullOrEmpty(sh)) j.P("shader", sh);
                j.P("useGameCloth", m.useGameCloth);
                j.Key("clothVariants"); j.Begin(); foreach (var v in m.clothVariants.Where(v => v.material)) j.P(v.color.ToString(), v.material.name); j.End();
                j.End();
            }
            j.CloseArr();
        }

        /// <summary>Tiny JSON writer (JsonUtility can't write dictionaries).</summary>
        class J
        {
            readonly StringBuilder b = new(); readonly Stack<bool> first = new(); int ind;
            void Sep() { if (first.Count > 0) { if (!first.Peek()) b.Append(','); first.Pop(); first.Push(false); } b.Append('\n').Append(' ', ind * 2); }
            public void Begin() { if (b.Length > 0 && b[^1] != ':') Sep(); b.Append('{'); first.Push(true); ind++; }
            public void End() { ind--; first.Pop(); b.Append('\n').Append(' ', ind * 2).Append('}'); }
            public void OpenArr() { b.Append('['); first.Push(true); ind++; }
            public void CloseArr() { ind--; first.Pop(); b.Append('\n').Append(' ', ind * 2).Append(']'); }
            public void Key(string k) { Sep(); b.Append(Q(k)).Append(':'); }
            public void P(string k, string v) { Key(k); b.Append(Q(v)); }
            public void P(string k, int v) { Key(k); b.Append(v); }
            public void P(string k, bool v) { Key(k); b.Append(v ? "true" : "false"); }
            public void V(string k, Vector3 v) { Key(k); b.Append('[').Append(F(v.x)).Append(',').Append(F(v.y)).Append(',').Append(F(v.z)).Append(']'); }
            public void Arr(string k, IEnumerable<string> v) { Key(k); b.Append('[').Append(string.Join(",", v.Select(Q))).Append(']'); }
            static string F(float f) => f.ToString("0.#####", CultureInfo.InvariantCulture);
            static string Q(string s) => "\"" + (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "") + "\"";
            public override string ToString() => b.ToString().TrimStart('\n', ' ');
        }
    }
}
