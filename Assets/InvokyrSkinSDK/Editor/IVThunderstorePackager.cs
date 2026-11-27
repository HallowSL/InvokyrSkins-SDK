using System.IO;
using System.IO.Compression;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace InvokyrSkinSDK.Editor
{
    /// <summary>Thunderstore-style zip: manifest.json, README.md, icon.png (256×256), plugins/InvokyrSkins_Custom/&lt;bundle&gt;.
    /// Set the dependency string to whatever the Invokyr community uses for the plugin + BepInEx pack.</summary>
    public static class IVThunderstorePackager
    {
        public static string Package(string bundlePath, string name, string version, string description, string author, Texture2D iconSource, string website = "")
        {
            var safe = new string(name.Where(c => char.IsLetterOrDigit(c) || c == '_').ToArray());
            if (string.IsNullOrEmpty(safe)) safe = "InvokyrSkin";
            var zip = Path.Combine(IVBundleBuilder.OutDir, $"{author}-{safe}-{version}.zip");
            if (File.Exists(zip)) File.Delete(zip);
            using var fs = new FileStream(zip, FileMode.Create);
            using var za = new ZipArchive(fs, ZipArchiveMode.Create);
            void Text(string entry, string text) { using var w = new StreamWriter(za.CreateEntry(entry).Open()); w.Write(text); }
            var desc = (description ?? "").Replace("\"", "'").Replace("\n", " ");
            if (desc.Length > 250) desc = desc.Substring(0, 250);
            var manifest = "{\n" +
                "  \"name\": \"" + safe + "\",\n" +
                "  \"version_number\": \"" + version + "\",\n" +
                "  \"website_url\": \"" + website + "\",\n" +
                "  \"description\": \"" + desc + "\",\n" +
                "  \"dependencies\": [\"InvokyrModding-InvokyrSkins-0.1.0\"]\n}\n";
            Text("manifest.json", manifest);
            Text("README.md", $"# {name}\n\n{description}\n\nBy {author}. Requires BepInEx 6 (IL2CPP) and InvokyrSkins.\n\nPick it in game with **F8** (skin menu).\n");
            using (var e = za.CreateEntry("plugins/InvokyrSkins_Custom/" + Path.GetFileName(bundlePath)).Open())
            using (var src = File.OpenRead(bundlePath)) src.CopyTo(e);
            using (var s = za.CreateEntry("icon.png").Open()) { var png = Icon(iconSource); s.Write(png, 0, png.Length); }
            Debug.Log("[InvokyrSkins] Thunderstore package: " + zip);
            return zip;
        }

        static byte[] Icon(Texture2D src)
        {
            var rt = RenderTexture.GetTemporary(256, 256, 0, RenderTextureFormat.ARGB32);
            Graphics.Blit(src ? src : Texture2D.grayTexture, rt);
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var t = new Texture2D(256, 256, TextureFormat.RGBA32, false); t.ReadPixels(new Rect(0, 0, 256, 256), 0, 0); t.Apply();
            RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
            var png = t.EncodeToPNG(); Object.DestroyImmediate(t); return png;
        }
    }
}
