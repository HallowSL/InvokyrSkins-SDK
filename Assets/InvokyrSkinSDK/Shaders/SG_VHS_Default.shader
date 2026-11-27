// Proxy for the game shader "Shader Graphs/SG_VHS_Default" (Invokyr). NAME INFERRED (SG_VHS_Default.shadergraph in the catalog); properties collected from the game materials that use it (pyjamas, eyes, glasses). Verify with Developer.DumpGameData.
// Defaults are the values of the game material "M_PJ_Female_Clothing_RED".
// The plugin swaps in the game's compiled shader by this exact name at runtime, so every property you set here
// carries over. The editor rendering below is only an approximation (albedo x tint, Lambert + ambient).
Shader "Shader Graphs/SG_VHS_Default"
{
    Properties
    {
        _BaseMap ("_BaseMap", 2D) = "white" {}
        _BaseMapSec ("_BaseMapSec", 2D) = "white" {}
        _MaskMap ("_MaskMap", 2D) = "white" {}
        _MaskRGB ("_MaskRGB", 2D) = "white" {}
        _SBMoss_598354a45f1d46fb946038e690218000_DirtNormal_1585302799_Texture2D ("_SBMoss_598354a45f1d46fb946038e690218000_DirtNormal_1585302799_Texture2D", 2D) = "white" {}
        _SBMoss_598354a45f1d46fb946038e690218000_Dirt_283609175_Texture2D ("_SBMoss_598354a45f1d46fb946038e690218000_Dirt_283609175_Texture2D", 2D) = "white" {}
        _SBMoss_598354a45f1d46fb946038e690218000_MossNormal_463482119_Texture2D ("_SBMoss_598354a45f1d46fb946038e690218000_MossNormal_463482119_Texture2D", 2D) = "white" {}
        _SBMoss_598354a45f1d46fb946038e690218000_Moss_3375582493_Texture2D ("_SBMoss_598354a45f1d46fb946038e690218000_Moss_3375582493_Texture2D", 2D) = "white" {}
        _SBSampleBiomeSimple_5a03574a5f244bcfac650ed9c2192026_ALB1_2286140929_Texture2D ("_SBSampleBiomeSimple_5a03574a5f244bcfac650ed9c2192026_ALB1_2286140929_Texture2D", 2D) = "white" {}
        _SBSampleBiomeSimple_5a03574a5f244bcfac650ed9c2192026_ALB2_1030685575_Texture2D ("_SBSampleBiomeSimple_5a03574a5f244bcfac650ed9c2192026_ALB2_1030685575_Texture2D", 2D) = "white" {}
        _SBSampleBiomeSimple_5a03574a5f244bcfac650ed9c2192026_Normal1_1742686670_Texture2D ("_SBSampleBiomeSimple_5a03574a5f244bcfac650ed9c2192026_Normal1_1742686670_Texture2D", 2D) = "white" {}
        _SBSampleBiomeSimple_5a03574a5f244bcfac650ed9c2192026_Normal2_2253244549_Texture2D ("_SBSampleBiomeSimple_5a03574a5f244bcfac650ed9c2192026_Normal2_2253244549_Texture2D", 2D) = "white" {}
        _SBSampleBiomeSimple_b0816b65138a46399da51b5316ba36ab_ALB1_2286140929_Texture2D ("_SBSampleBiomeSimple_b0816b65138a46399da51b5316ba36ab_ALB1_2286140929_Texture2D", 2D) = "white" {}
        _SBSampleBiomeSimple_b0816b65138a46399da51b5316ba36ab_ALB2_1030685575_Texture2D ("_SBSampleBiomeSimple_b0816b65138a46399da51b5316ba36ab_ALB2_1030685575_Texture2D", 2D) = "white" {}
        _SBSampleBiomeSimple_b0816b65138a46399da51b5316ba36ab_Normal1_1742686670_Texture2D ("_SBSampleBiomeSimple_b0816b65138a46399da51b5316ba36ab_Normal1_1742686670_Texture2D", 2D) = "white" {}
        _SBSampleBiomeSimple_b0816b65138a46399da51b5316ba36ab_Normal2_2253244549_Texture2D ("_SBSampleBiomeSimple_b0816b65138a46399da51b5316ba36ab_Normal2_2253244549_Texture2D", 2D) = "white" {}
        _SampleTexture2D_b1a17a81c2fe4c02848820b57d10496f_Texture_1_Texture2D ("_SampleTexture2D_b1a17a81c2fe4c02848820b57d10496f_Texture_1_Texture2D", 2D) = "white" {}
        _Smoothness ("_Smoothness", 2D) = "white" {}
        _Smoothness_1 ("_Smoothness_1", 2D) = "white" {}
        _Texture2DAsset_d4284fa41ea344a0bf7ecaa71d6cb754_Out_0_Texture2D ("_Texture2DAsset_d4284fa41ea344a0bf7ecaa71d6cb754_Out_0_Texture2D", 2D) = "white" {}
        _Triplanar_8cde0d5c14414129a6854dc4c7d89248_Texture_1_Texture2D ("_Triplanar_8cde0d5c14414129a6854dc4c7d89248_Texture_1_Texture2D", 2D) = "white" {}
        _ASH_Color1 ("_ASH_Color1", Color) = (1,1,1,1)
        _ASH_Color2 ("_ASH_Color2", Color) = (0.6981,0.6981,0.6981,1)
        _AlbedoColor ("_AlbedoColor", Color) = (1,1,1,1)
        _BaseColor ("_BaseColor", Color) = (1,1,1,1)
        _BiomeDirection ("_BiomeDirection", Color) = (0,1,0,0)
        _COLOR_AlbedoColor ("_COLOR_AlbedoColor", Color) = (1,1,1,0)
        _Color ("_Color", Color) = (1,1,1,1)
        _ColorMask ("_ColorMask", Color) = (1,1,1,0)
        _DESERT_Color1 ("_DESERT_Color1", Color) = (1,0.9993,0.8632,1)
        _DESERT_Color2 ("_DESERT_Color2", Color) = (1,0.9535,0.8255,1)
        _DamageTint ("_DamageTint", Color) = (145.3,143.6,21.25,1)
        _EmissionColor ("_EmissionColor", Color) = (0,0,0,1)
        _FROST_InnerFrostPosition ("_FROST_InnerFrostPosition", Color) = (0,0,0,0)
        _FresnelColor ("_FresnelColor", Color) = (1,0.251,0,1)
        _GLOBAL_Offset ("_GLOBAL_Offset", Color) = (0,0,0,0)
        _GLOBAL_Tilling ("_GLOBAL_Tilling", Color) = (1,1,0,0)
        _ICE_IceColor ("_ICE_IceColor", Color) = (0,0.3351,0.749,0)
        _IceColor ("_IceColor", Color) = (0.4548,0.5776,0.6902,1)
        _InnerFrostPosition ("_InnerFrostPosition", Color) = (0,0,0,0)
        _InteractionColor ("_InteractionColor", Color) = (1,0.5843,0,1)
        _InteractionDistances ("_InteractionDistances", Color) = (5,3,0.1,0)
        _MASK_ColorMask ("_MASK_ColorMask", Color) = (0,0,0,0)
        _MASK_ColorMaskB ("_MASK_ColorMaskB", Color) = (1,1,1,0)
        _MASK_ColorMaskG ("_MASK_ColorMaskG", Color) = (0,0,0,0)
        _MASK_ColorMaskR ("_MASK_ColorMaskR", Color) = (1,1,1,0)
        _MASK_ColorMask_B ("_MASK_ColorMask_B", Color) = (1,1,1,1)
        _MASK_ColorMask_G ("_MASK_ColorMask_G", Color) = (1,1,1,1)
        _MASK_ColorMask_R ("_MASK_ColorMask_R", Color) = (1,1,1,1)
        _MASK_EmissionColor ("_MASK_EmissionColor", Color) = (0,0,0,0)
        _MOSS_DirtColor ("_MOSS_DirtColor", Color) = (0.698,0.698,0.698,1)
        _MOSS_MossColor ("_MOSS_MossColor", Color) = (1,1,1,1)
        _Offset ("_Offset", Color) = (0,0,0,0)
        _RENDER_ClearCoatChannelToKeep ("_RENDER_ClearCoatChannelToKeep", Color) = (1,0,0,0)
        _SnowDirection ("_SnowDirection", Color) = (0,1,0,0)
        _SpecColor ("_SpecColor", Color) = (0.2,0.2,0.2,1)
        _Tilling ("_Tilling", Color) = (1,1,0,0)
        _Tilling_1 ("_Tilling_1", Color) = (1,1,0,0)
        _vertexColorToKeep ("_vertexColorToKeep", Color) = (0,0,0,0)
        _AO ("_AO", Float) = 0
        _AOIntensity ("_AOIntensity", Float) = 0
        _ASH_DistoPower ("_ASH_DistoPower", Float) = 0.2
        _ASH_SizeBottom ("_ASH_SizeBottom", Float) = 0.3
        _ASH_SizeSidesAndTop ("_ASH_SizeSidesAndTop", Float) = 0.7
        _AddPrecomputedVelocity ("_AddPrecomputedVelocity", Float) = 0
        _BEVELDECAL ("_BEVELDECAL", Float) = 0
        _Biome ("_Biome", Float) = 1
        _BiomeAmount ("_BiomeAmount", Float) = 0.494
        _BiomeBlend ("_BiomeBlend", Float) = 0.05
        _BiomeDistance ("_BiomeDistance", Float) = 0.1
        _BiomeDistanceRange ("_BiomeDistanceRange", Float) = 3
        _BiomeDistanceRange_1 ("_BiomeDistanceRange_1", Float) = 1
        _BiomeLevel ("_BiomeLevel", Float) = 3
        _BiomeLevelRange ("_BiomeLevelRange", Float) = 3
        _BumpScale ("_BumpScale", Float) = 1
        _COLOR_AlphaClip ("_COLOR_AlphaClip", Float) = 0.5
        _COLOR_ForceClipTextureAlpha ("_COLOR_ForceClipTextureAlpha", Float) = 1
        _COLOR_Opacity ("_COLOR_Opacity", Float) = 1
        _COLOR_TexLerp ("_COLOR_TexLerp", Float) = 0
        _ClearCoatMask ("_ClearCoatMask", Float) = 0
        _ClearCoatSmoothness ("_ClearCoatSmoothness", Float) = 0
        _Cutoff ("_Cutoff", Float) = 0.5
        _DESERT_Amount ("_DESERT_Amount", Float) = 0.957
        _DESERT_AmountSecondary ("_DESERT_AmountSecondary", Float) = 0.464
        _DESERT_Contrast ("_DESERT_Contrast", Float) = 0.009
        _DESERT_DistoPower ("_DESERT_DistoPower", Float) = 0.1
        _DESERT_Size ("_DESERT_Size", Float) = 0.26
        _DESERT_SizeBottom ("_DESERT_SizeBottom", Float) = 0.12
        _DESERT_SizeSidesAndTop ("_DESERT_SizeSidesAndTop", Float) = 0.25
        _DF ("_DF", Float) = 0
        _DamageFeedback ("_DamageFeedback", Float) = 0
        _DetailAlbedoMapScale ("_DetailAlbedoMapScale", Float) = 1
        _DetailNormalMapScale ("_DetailNormalMapScale", Float) = 1
        _EmissionIntensity ("_EmissionIntensity", Float) = 0
        _EnvironmentReflections ("_EnvironmentReflections", Float) = 1
        _FOG_InnerFogNoise ("_FOG_InnerFogNoise", Float) = 50
        _FOG_InnerFogPower ("_FOG_InnerFogPower", Float) = 0.8
        _FROST_FrostMiddleStrength ("_FROST_FrostMiddleStrength", Float) = 1.5
        _FROST_FrostStrength ("_FROST_FrostStrength", Float) = 0.4
        _FakeClearCoat ("_FakeClearCoat", Float) = 0
        _FlipVc ("_FlipVc", Float) = 0
        _Floating ("_Floating", Float) = 0
        _FresnelDistance ("_FresnelDistance", Float) = 0
        _FresnelIntensity ("_FresnelIntensity", Float) = 1
        _FresnelPower ("_FresnelPower", Float) = 0.5
        _FrostMiddleStrength ("_FrostMiddleStrength", Float) = 0.1
        _FrostStrength ("_FrostStrength", Float) = 4
        _GlossMapScale ("_GlossMapScale", Float) = 0.2
        _Glossiness ("_Glossiness", Float) = 0.5
        _GlossyReflections ("_GlossyReflections", Float) = 1
        _ICE_Ice ("_ICE_Ice", Float) = 0
        _ICE_IceDistorsionNoiseTilling ("_ICE_IceDistorsionNoiseTilling", Float) = 2
        _ICE_IceDistortionPower ("_ICE_IceDistortionPower", Float) = 4
        _ICE_IceIntensityXZ ("_ICE_IceIntensityXZ", Float) = 7
        _ICE_IceRefractStrength ("_ICE_IceRefractStrength", Float) = 0.1
        _ICE_IceRefractionXZIntensity ("_ICE_IceRefractionXZIntensity", Float) = 0.05
        _ICE_IceRefractionXZTilling ("_ICE_IceRefractionXZTilling", Float) = 200
        _ICE_IceTilling ("_ICE_IceTilling", Float) = 0.25
        _INNER ("_INNER", Float) = 0
        _ISCOCOON ("_ISCOCOON", Float) = 0
        _ISHORSEMAN ("_ISHORSEMAN", Float) = 0
        _IceDistorsionNoiseTilling ("_IceDistorsionNoiseTilling", Float) = 7.5
        _IceDistortionPower ("_IceDistortionPower", Float) = 0.1
        _IceRefractStrength ("_IceRefractStrength", Float) = 10
        _IceRefractTilling ("_IceRefractTilling", Float) = 0.65
        _IceTilling ("_IceTilling", Float) = 0.75
        _Inner ("_Inner", Float) = 0
        _InnerFogNoise ("_InnerFogNoise", Float) = 3
        _InnerFogPower ("_InnerFogPower", Float) = 0
        _Interaction ("_Interaction", Float) = 1
        _InteractionCellDensity ("_InteractionCellDensity", Float) = 1
        _InteractionFresnelPower ("_InteractionFresnelPower", Float) = 0.25
        _InteractionSpeed ("_InteractionSpeed", Float) = 2
        _IsAssetNexus ("_IsAssetNexus", Float) = 0
        _IsAssetNexus_1 ("_IsAssetNexus_1", Float) = 0
        _Life ("_Life", Float) = 1
        _MASK_EmissionIntensity ("_MASK_EmissionIntensity", Float) = 0
        _MELT_Power ("_MELT_Power", Float) = 0.5
        _MELT_Speed ("_MELT_Speed", Float) = 0.02
        _MELT_Start ("_MELT_Start", Float) = 0.01
        _MELT_Strength ("_MELT_Strength", Float) = 0.1
        _MOSS_MossAmount ("_MOSS_MossAmount", Float) = 0.5
        _MOSS_MossAmountSecondary ("_MOSS_MossAmountSecondary", Float) = 0.449
        _MOSS_MossContrast ("_MOSS_MossContrast", Float) = 0.4
        _MOSS_MossSize ("_MOSS_MossSize", Float) = 0.81
        _Melt ("_Melt", Float) = 0
        _Metallic ("_Metallic", Float) = 0
        _NoiseSize ("_NoiseSize", Float) = 3
        _NormalStrenght ("_NormalStrenght", Float) = 1
        _OcclusionStrength ("_OcclusionStrength", Float) = 1
        _Opacity ("_Opacity", Float) = 1
        _Parallax ("_Parallax", Float) = 0.02
        _RENDER_AO ("_RENDER_AO", Float) = 0
        _RENDER_ClearCoatMargin ("_RENDER_ClearCoatMargin", Float) = 0.2
        _RENDER_ClearCoatMax ("_RENDER_ClearCoatMax", Float) = 0.8
        _RENDER_ClearCoatPos ("_RENDER_ClearCoatPos", Float) = 0.7
        _RENDER_FAKECLEARCOAT ("_RENDER_FAKECLEARCOAT", Float) = 0
        _RENDER_IsAssetNexus ("_RENDER_IsAssetNexus", Float) = 0
        _RENDER_NormalStrenght ("_RENDER_NormalStrenght", Float) = 1
        _RENDER_Reflection ("_RENDER_Reflection", Float) = 1
        _RESTRICTED_FlipUV ("_RESTRICTED_FlipUV", Float) = 0
        _Random ("_Random", Float) = 0
        _Reflection ("_Reflection", Float) = 0.2
        _ReverseMetallic ("_ReverseMetallic", Float) = 0
        _ReverseNormal ("_ReverseNormal", Float) = 0
        _ReverseRoughness ("_ReverseRoughness", Float) = 0
        _RoughnessAttenuation ("_RoughnessAttenuation", Float) = 0
        _SNOWBUILDUP_SnowAmount ("_SNOWBUILDUP_SnowAmount", Float) = 0.75
        _SNOWBUILDUP_SnowDistance ("_SNOWBUILDUP_SnowDistance", Float) = 2
        _SNOWBUILDUP_SnowDistanceRange ("_SNOWBUILDUP_SnowDistanceRange", Float) = 0.65
        _SNOWBUILDUP_SnowLevel ("_SNOWBUILDUP_SnowLevel", Float) = 5
        _ScaleFloating ("_ScaleFloating", Float) = 2
        _ShrinkId ("_ShrinkId", Float) = -1
        _Smoothness ("_Smoothness", Float) = 0.5
        _SmoothnessTextureChannel ("_SmoothnessTextureChannel", Float) = 0
        _SnowAmount ("_SnowAmount", Float) = 1
        _SnowBlend ("_SnowBlend", Float) = 0.395
        _SnowBlend_1 ("_SnowBlend_1", Float) = 0.417
        _SpecularHighlights ("_SpecularHighlights", Float) = 1
        _SpeedFloatingX ("_SpeedFloatingX", Float) = 2
        _SpeedFloatingY ("_SpeedFloatingY", Float) = 1.75
        _TRIPLANARMAT ("_TRIPLANARMAT", Float) = 0
        _TangentRotation ("_TangentRotation", Float) = 0
        _TexLerp ("_TexLerp", Float) = 0
        _TillingMotif ("_TillingMotif", Float) = 3
        _USEALBEDOSEC ("_USEALBEDOSEC", Float) = 0
        _USEALPHA ("_USEALPHA", Float) = 0
        _USEBIOME ("_USEBIOME", Float) = 0
        _USEDAMAGEFEEDBACK ("_USEDAMAGEFEEDBACK", Float) = 0
        _USEMASKMAP ("_USEMASKMAP", Float) = 0
        _USEMASKRGB ("_USEMASKRGB", Float) = 0
        _USESHRINK ("_USESHRINK", Float) = 1
        _UseBiome ("_UseBiome", Float) = 0
        _UseDitheredBorder ("_UseDitheredBorder", Float) = 0
        _UseInteractionVision ("_UseInteractionVision", Float) = 0
        _UseMaskMap ("_UseMaskMap", Float) = 0
        _UseObjectPos ("_UseObjectPos", Float) = 0
        _UseRoughToMetallic ("_UseRoughToMetallic", Float) = 0
        _Usefresnel ("_Usefresnel", Float) = 0
        _addDitheredBorder ("_addDitheredBorder", Float) = 0
        _darkBotomInfluence ("_darkBotomInfluence", Float) = 0
        _distorsionNoisePower ("_distorsionNoisePower", Float) = 4
        _flipB ("_flipB", Float) = 0
        _flipR ("_flipR", Float) = 0
        _groundPosition ("_groundPosition", Float) = 0
        _marginDitheredBorder ("_marginDitheredBorder", Float) = 0
        _marginPow ("_marginPow", Float) = 0
        _pos ("_pos", Float) = 0
        _tillingDistorsionNoise ("_tillingDistorsionNoise", Float) = 2
        _useY ("_useY", Float) = 0
        [HideInInspector] _Cull ("_Cull", Float) = 2
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            Cull [_Cull]
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
    float4 _BaseMap_ST;

            CBUFFER_END
            struct A { float4 pos : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; };
            struct V { float4 pos : SV_POSITION; float3 n : TEXCOORD1; float2 uv : TEXCOORD0; };
            V vert(A i) { V o; o.pos = TransformObjectToHClip(i.pos.xyz); o.n = TransformObjectToWorldNormal(i.n); o.uv = i.uv; return o; }
            half4 frag(V i) : SV_Target
            {
                half4 c = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv);
                Light l = GetMainLight();
                half nl = saturate(dot(normalize(i.n), l.direction)) * 0.8h + 0.25h;
                return half4(c.rgb * float3(1,1,1) * nl * l.color, 1);
            }
            ENDHLSL
        }
        // Own shadow/depth passes. Reusing URP Lit's passes would import Lit's property sheet
        // (_Smoothness as a float) and clash with the game's property types (_Smoothness is a texture here).
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ZTest LEqual ColorMask 0 Cull [_Cull]
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            struct A { float4 pos : POSITION; float3 n : NORMAL; };
            float4 vert(A i) : SV_POSITION
            {
                float3 ws = TransformObjectToWorld(i.pos.xyz);
                float3 nws = TransformObjectToWorldNormal(i.n);
                float4 cs = TransformWorldToHClip(ApplyShadowBias(ws, nws, _LightDirection));
                #if UNITY_REVERSED_Z
                cs.z = min(cs.z, UNITY_NEAR_CLIP_VALUE);
                #else
                cs.z = max(cs.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                return cs;
            }
            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On ColorMask R Cull [_Cull]
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 vert(float4 pos : POSITION) : SV_POSITION { return TransformObjectToHClip(pos.xyz); }
            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }
    }
    FallBack Off
}
