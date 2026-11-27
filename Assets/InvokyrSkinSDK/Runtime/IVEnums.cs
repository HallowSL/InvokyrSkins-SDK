namespace InvokyrSkinSDK
{
    /// <summary>User.UserInstancesManager.EPlayerCharacter values.</summary>
    public enum IVCharacter { Red = 0, Specs = 1, Tank = 2, Ziggy = 3, Carl = 4, Bobby = 5, Susan = 6, Lily = 7 }
    public enum IVGender { Female, Male }
    public enum IVSkinMode { Outfit, FullBodyReplacement }
    public enum IVRigMode { GameRig, FollowRig }
    public enum IVRetargetRigMode { FollowRig, BakeToGameRig }
    public enum IVPart { Body, Head, Hair, Face, Glasses, Mouth, Accessory }
    public enum IVPoseMatch { MuscleSpace, BoneDirections, None }
    public enum IVScaleBy { HeadHeight, HipHeight, None }
    public enum IVShaderChoice { KeepMaterialShader, VHSCharacter, VHSSkin, CharacterHair, VHSDefault, URPLit, Custom }
    /// <summary>SOClothConfig.ClothColor (GOLD only exists for the male pyjamas).</summary>
    public enum IVClothColor { PURPLE, DARKBLUE, BLUE, GREEN, YELLOW, RED, PINK, WHITE, GOLD }
    public enum IVJigglePreset { Soft, Bouncy, Stiff, Floppy, Custom }

    public static class IVCharacters
    {
        public static IVGender GenderOf(IVCharacter c) => c is IVCharacter.Red or IVCharacter.Specs or IVCharacter.Susan or IVCharacter.Lily ? IVGender.Female : IVGender.Male;
        public static string ShaderName(IVShaderChoice s, string custom) => s switch
        {
            IVShaderChoice.VHSCharacter => "Shader Graphs/SG_VHS_Character",
            IVShaderChoice.VHSSkin => "Shader Graphs/SG_VHS_Skin",
            IVShaderChoice.CharacterHair => "Shader Graphs/SG_CharacterHair",
            IVShaderChoice.VHSDefault => "Shader Graphs/SG_VHS_Default",
            IVShaderChoice.URPLit => "Universal Render Pipeline/Lit",
            IVShaderChoice.Custom => custom,
            _ => "",
        };
    }
}
