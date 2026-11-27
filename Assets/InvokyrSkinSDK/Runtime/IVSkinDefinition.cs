using System;
using System.Collections.Generic;
using UnityEngine;

namespace InvokyrSkinSDK
{
    [Serializable]
    public class IVClothVariant { public IVClothColor color; public Material material; }

    [Serializable]
    public class IVMaterialSlot
    {
        public int slot;
        public Material material;
        public IVShaderChoice shader = IVShaderChoice.KeepMaterialShader;
        public string customShader;
        [Tooltip("Use the game's current pyjama material in this slot (PlayerRigConfig.ChangeCloth).")]
        public bool useGameCloth;
        public List<IVClothVariant> clothVariants = new();
    }

    [Serializable]
    public class IVPartEntry
    {
        public Renderer renderer;
        public IVPart part = IVPart.Body;
        [Tooltip("Game renderer whose visibility/shadow/layer state this renderer copies (empty = same part, else body).")]
        public string mirrorFrom;
        public List<IVMaterialSlot> materials = new();
    }

    [Serializable]
    public class IVHeldItem
    {
        [Tooltip("RH.ItemAnchor, LH.ItemAnchor, 2H.ItemAnchor, FlashlightAnchor, FlashlightSecondaryAnchor, HeadAnchor, TetherTransform")]
        public string target = "RH.ItemAnchor";
        public Vector3 position;
        public Vector3 rotation;
        public Vector3 scale = Vector3.one;
    }

    [Serializable]
    public class IVTranslation { public string language = "fr"; public string name; [TextArea] public string description; }

    [CreateAssetMenu(menuName = "Invokyr/Skin Definition", fileName = "NewIVSkin")]
    public class IVSkinDefinition : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Globally unique, lowercase: yourname.red_knight")]
        public string id = "yourname.newskin";
        public string displayName = "New Skin";
        [TextArea] public string description;
        public string author;
        public string version = "1.0.0";
        public List<IVTranslation> translations = new();

        [Header("Target")]
        public IVCharacter character = IVCharacter.Red;
        [Tooltip("Other characters with the same skeleton family (female: Red/Specs/Susan/Lily, male: Tank/Ziggy/Carl/Bobby).")]
        public List<IVCharacter> alsoFor = new();
        public IVSkinMode mode = IVSkinMode.Outfit;
        public IVRigMode rigMode = IVRigMode.GameRig;

        [Header("Content")]
        public GameObject prefab;
        public IVFollowRigAsset followRig;
        public List<IVPartEntry> parts = new();
        public List<IVPart> hideParts = new();
        public List<string> hideRenderers = new();
        public List<string> keepRenderers = new();
        public bool hideGameHeadGear;
        public Texture2D portrait;

        [Header("First person (shared LR_Player.Male arms)")]
        public GameObject firstPersonPrefab;
        public bool hideFirstPersonArms = true;
        public List<IVMaterialSlot> firstPersonMaterials = new();

        [Header("Held items")]
        public List<IVHeldItem> heldItems = new();

        [Header("Humanoid retarget")]
        public GameObject humanoidSource;
        public IVRetargetSettings retarget = new();

        public string BundleFileName => id + ".ivskin";
    }

    [Serializable]
    public class IVRetargetSettings
    {
        public IVRetargetRigMode rigMode = IVRetargetRigMode.FollowRig;
        public IVSkinMode mode = IVSkinMode.FullBodyReplacement;
        public IVPoseMatch poseMatch = IVPoseMatch.MuscleSpace;
        public IVScaleBy scaleBy = IVScaleBy.HeadHeight;
        public float scaleMultiplier = 1f;
        [Tooltip("Bake mode: move vertices with their joints onto the game rig joints.")]
        public bool fitToRig = true;
        public bool includeStaticMeshes = true;
        public bool fixMetacarpals = true;
        public bool matchPalmRoll = true;
        public bool armIK = true;
        public List<IVExtraLink> extraLinks = new();
        public List<IVJiggleChain> jiggleChains = new();
    }

    [Serializable]
    public class IVExtraLink { public string modelBone; public string gameBone; public bool copyPosition; }

    [Serializable]
    public class IVJiggleChain
    {
        public string rootBone;
        public bool includeChildren = true;
        public IVJigglePreset preset = IVJigglePreset.Soft;
        [Range(0, 1)] public float stiffness = 0.15f;
        [Range(0, 1)] public float damping = 0.2f;
        [Range(0, 2)] public float gravity = 0f;

        public void ApplyPreset()
        {
            switch (preset)
            {
                case IVJigglePreset.Soft: stiffness = 0.15f; damping = 0.2f; gravity = 0.1f; break;
                case IVJigglePreset.Bouncy: stiffness = 0.08f; damping = 0.05f; gravity = 0.05f; break;
                case IVJigglePreset.Stiff: stiffness = 0.45f; damping = 0.35f; gravity = 0f; break;
                case IVJigglePreset.Floppy: stiffness = 0.03f; damping = 0.1f; gravity = 0.6f; break;
            }
        }
    }
}
