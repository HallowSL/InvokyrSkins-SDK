using System.Collections.Generic;
using UnityEngine;

namespace InvokyrSkinSDK
{
    /// <summary>Several skins in one .ivskin bundle.</summary>
    [CreateAssetMenu(menuName = "Invokyr/Skin Pack", fileName = "NewIVSkinPack")]
    public class IVSkinPack : ScriptableObject
    {
        public string packId = "yourname.pack";
        public string displayName = "My Skin Pack";
        public string author;
        public string version = "1.0.0";
        [TextArea] public string description;
        public List<IVSkinDefinition> skins = new();
        public string BundleFileName => packId + ".ivskin";
    }
}
