using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

namespace InvokyrSkinSDK.Editor
{
    public static class IVValidator
    {
        public enum Sev { Info, Warning, Error }
        public struct Msg { public Sev sev; public string text; public override string ToString() => $"[{sev}] {text}"; }

        static readonly HashSet<string> KnownShaders = new()
        {
            "Shader Graphs/SG_VHS_Character", "Shader Graphs/SG_VHS_Skin", "Shader Graphs/SG_CharacterHair", "Shader Graphs/SG_VHS_Default",
            "Shader Graphs/SG_VHS_Eyes", "Shader Graphs/SG_Glass", "Universal Render Pipeline/Lit", "Universal Render Pipeline/Unlit", "Universal Render Pipeline/Simple Lit",
        };

        public static List<Msg> Validate(IVSkinDefinition d)
        {
            var m = new List<Msg>();
            void E(string s) => m.Add(new Msg { sev = Sev.Error, text = s });
            void W(string s) => m.Add(new Msg { sev = Sev.Warning, text = s });
            void I(string s) => m.Add(new Msg { sev = Sev.Info, text = s });

            if (string.IsNullOrEmpty(d.id) || !Regex.IsMatch(d.id, @"^[a-z0-9_\-]+\.[a-z0-9_.\-]+$")) E($"id '{d.id}' must look like yourname.skin_name (lowercase, one dot at least).");
            if (string.IsNullOrWhiteSpace(d.displayName)) W("No display name.");
            if (!d.prefab) { E("No prefab/model."); return m; }

            // scripts can't load in an IL2CPP game
            foreach (var c in d.prefab.GetComponentsInChildren<Component>(true))
            {
                if (c == null) { E("Missing script on the prefab."); continue; }
                var asm = c.GetType().Assembly.GetName().Name;
                if (!asm.StartsWith("UnityEngine") && !asm.StartsWith("Unity.")) E($"{c.gameObject.name}: component {c.GetType().Name} ({asm}) - custom scripts can't be loaded by Invokyr (IL2CPP). Remove it.");
            }

            var smrs = d.prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            if (smrs.Length == 0 && d.prefab.GetComponentsInChildren<MeshRenderer>(true).Length == 0) E("Prefab has no renderers.");

            var targets = new[] { d.character }.Concat(d.alsoFor).Distinct().ToList();
            if (d.rigMode == IVRigMode.GameRig)
            {
                foreach (var c in targets)
                {
                    var names = IVRigDatabase.BoneNames(c);
                    foreach (var r in smrs)
                    {
                        var missing = r.bones.Where(b => b && !names.Contains(b.name)).Select(b => b.name).Distinct().ToList();
                        if (missing.Count > 0) (c == d.character ? (System.Action<string>)E : W)($"{r.name}: {missing.Count} bone(s) not in {c}'s rig, e.g. {string.Join(", ", missing.Take(5))}");
                    }
                }
                if (targets.Any(c => IVCharacters.GenderOf(c) != IVCharacters.GenderOf(d.character))) W("alsoFor mixes female and male characters - their skeletons differ (229 vs 161 bones).");
            }
            else
            {
                if (!d.followRig) E("FollowRig mode needs a follow-rig asset (run Retarget Humanoid).");
                else if (d.followRig.data.links.Count < 10) W($"Follow rig has only {d.followRig.data.links.Count} links.");
            }

            foreach (var r in d.prefab.GetComponentsInChildren<Renderer>(true))
                foreach (var mat in r.sharedMaterials)
                {
                    if (!mat) { W($"{r.name}: empty material slot."); continue; }
                    var entry = d.parts.FirstOrDefault(p => p.renderer == r)?.materials;
                    var sn = mat.shader ? mat.shader.name : "";
                    if (!KnownShaders.Contains(sn) && (entry == null || entry.All(e => e.shader == IVShaderChoice.KeepMaterialShader)))
                        W($"{r.name}/{mat.name}: shader '{sn}' isn't a game shader - it will render with the bundle's copy (may be pink if it doesn't compile for the game). Use a proxy under InvokyrSkinSDK/Shaders or URP/Lit.");
                }

            foreach (var p in d.parts) if (p.renderer && !p.renderer.transform.IsChildOf(d.prefab.transform)) E($"Part renderer {p.renderer.name} is not inside the prefab.");
            if (d.mode == IVSkinMode.Outfit && d.hideParts.Count == 0 && d.hideRenderers.Count == 0) I("Outfit hides nothing - the game body stays visible under it (fine for accessories).");
            if (d.portrait)
            {
                if (d.portrait.width != d.portrait.height) W($"Portrait is {d.portrait.width}×{d.portrait.height}; the game's portrait quads look square - unverified, check in game.");
            }
            else I("No portrait - the lobby portrait stays the character's default.");
            if (d.firstPersonPrefab)
            {
                var fp = IVRigDatabase.Local.renderers.First().bones.ToHashSet();
                foreach (var r in d.firstPersonPrefab.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                {
                    var miss = r.bones.Where(b => b && !fp.Contains(b.name)).Select(b => b.name).Distinct().ToList();
                    if (miss.Count > 0) E($"First person {r.name}: bones not in LR_Player.Male: {string.Join(", ", miss.Take(5))}");
                }
            }
            if (m.All(x => x.sev != Sev.Error)) I("No errors.");
            return m;
        }
    }
}
