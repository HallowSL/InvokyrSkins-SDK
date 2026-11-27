// Proxy for the game shader "Shader Graphs/SG_CharacterHair" (Invokyr). Property block extracted from the game (verified).
// Defaults are the values of the game material "M_Red_Hair".
// The plugin swaps in the game's compiled shader by this exact name at runtime, so every property you set here
// carries over. The editor rendering below is only an approximation (albedo x tint, Lambert + ambient).
Shader "Shader Graphs/SG_CharacterHair"
{
    Properties
    {
        _Albedo ("_Albedo", 2D) = "white" {}
        _AlbedoColor ("_AlbedoColor", Color) = (1,0.1016,0.1016,0)
        _NAOS ("_NAOS", 2D) = "white" {}
        _Aging ("_Aging", Range(0,1)) = 0
        _normalPower ("_normalPower", Float) = 1
        _aoEdge1 ("_aoEdge1", Range(0,1)) = 0.5
        _aoEdge2 ("_aoEdge2", Range(0,1)) = 0
        _AoAdd ("_AoAdd", Range(0,1)) = 0.29
        _SmooEdge2_1 ("_SmooEdge2_1", Float) = 0.75
        _SmooEdge1_1 ("_SmooEdge1_1", Float) = 1
        _windSpeed ("_windSpeed", Float) = 0.1
        _windTilling ("_windTilling", Float) = 3
        _windDivider ("_windDivider", Float) = 200
        _Clip ("_Clip", Range(0,1)) = 0.1
        _noMovement ("_noMovement", Float) = 1
        _pos ("_pos", Vector) = (-16.29,0.9643,-12.33,0)
        _verletMovementDivider ("_verletMovementDivider", Float) = 1
        _useProximityDither ("_useProximityDither", Float) = 1
        _useObjectYNotUvY ("_useObjectYNotUvY", Float) = 1
        _limit0 ("_limit0", Float) = -2
        _limit1 ("_limit1", Float) = 1.5
        _Opacity ("_Opacity", Range(0,1)) = 1
        _isTransparent ("_isTransparent", Float) = 0
        _AlphaBoost ("_AlphaBoost", Float) = 0
        _AlphaBoostDither ("_AlphaBoostDither", Float) = 0.5
        _DamageTint ("_DamageTint", Color) = (0,0,0,0)
        _Fresenl ("_Fresenl", Float) = 0.1
        _Size ("_Size", Float) = 40
        _AnisoOffset ("_AnisoOffset", Range(0,1)) = 0
        _lightRotation ("_lightRotation", Vector) = (90,90,0,0)
        _previewLightRotation ("_previewLightRotation", Float) = 0
        _SmooEdge2_2 ("_SmooEdge2_2", Float) = 0
        _SmooEdge1_2 ("_SmooEdge1_2", Float) = 0.75
        _Random ("_Random", Float) = 0
        _ShrinkId ("_ShrinkId", Float) = -1
        _Texture2DAsset_a2dd25966ab1439e8b65d692244fe91e_Out_0_Texture2D ("_Texture2DAsset_a2dd25966ab1439e8b65d692244fe91e_Out_0_Texture2D", 2D) = "white" {}
        [HideInInspector] _Cull ("_Cull", Float) = 0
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
            TEXTURE2D(_Albedo); SAMPLER(sampler_Albedo);
            CBUFFER_START(UnityPerMaterial)
    float4 _Albedo_ST;
    float4 _AlbedoColor;
            CBUFFER_END
            struct A { float4 pos : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; };
            struct V { float4 pos : SV_POSITION; float3 n : TEXCOORD1; float2 uv : TEXCOORD0; };
            V vert(A i) { V o; o.pos = TransformObjectToHClip(i.pos.xyz); o.n = TransformObjectToWorldNormal(i.n); o.uv = i.uv; return o; }
            half4 frag(V i) : SV_Target
            {
                half4 c = SAMPLE_TEXTURE2D(_Albedo, sampler_Albedo, i.uv);
                Light l = GetMainLight();
                half nl = saturate(dot(normalize(i.n), l.direction)) * 0.8h + 0.25h;
                return half4(c.rgb * _AlbedoColor.rgb * nl * l.color, 1);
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
