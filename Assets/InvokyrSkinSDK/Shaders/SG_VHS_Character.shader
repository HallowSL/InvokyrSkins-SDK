// Proxy for the game shader "Shader Graphs/SG_VHS_Character" (Invokyr). Property block extracted from the game (verified).
// Defaults are the values of the game material "SG_VHS_Character".
// The plugin swaps in the game's compiled shader by this exact name at runtime, so every property you set here
// carries over. The editor rendering below is only an approximation (albedo x tint, Lambert + ambient).
Shader "Shader Graphs/SG_VHS_Character"
{
    Properties
    {
        _Tilling ("_Tilling", Vector) = (1,1,0,0)
        _Offset ("_Offset", Vector) = (0,0,0,0)
        _BaseMap ("_BaseMap", 2D) = "white" {}
        _AlbedoColor ("_AlbedoColor", Color) = (1,1,1,0)
        _BaseMapSec ("_BaseMapSec", 2D) = "white" {}
        _TexLerp ("_TexLerp", Range(0,1)) = 0
        _COLOR_ForceClipTextureAlpha ("_COLOR_ForceClipTextureAlpha", Float) = 1
        _COLOR_IgnoreMaskMapAlpha ("_COLOR_IgnoreMaskMapAlpha", Float) = 0
        _Opacity ("_Opacity", Range(0,1)) = 1
        _Smoothness ("_Smoothness", 2D) = "white" {}
        _SmoothnessSec ("_SmoothnessSec", 2D) = "white" {}
        _Reflection ("_Reflection", Range(0,1)) = 0
        _MaskMap ("_MaskMap", 2D) = "white" {}
        _EmissionIntensity ("_EmissionIntensity", Range(0,1)) = 0
        _EmissionColor ("_EmissionColor", Color) = (0,0,0,0)
        _ColorMask ("_ColorMask", Color) = (0,0,0,0)
        _NoiseTexture ("_NoiseTexture", 2D) = "white" {}
        _COCOON_AlphaClip ("_COCOON_AlphaClip", Range(0,1)) = 0.5
        _NoiseTiling ("_NoiseTiling", Vector) = (0.15,1.5,0,0)
        _WIND_IsWindEnabled ("_WIND_IsWindEnabled", Float) = 0
        _WIND_WindStrength ("_WIND_WindStrength", Float) = 0
        _WIND_WindDensity ("_WIND_WindDensity", Float) = 0
        _WIND_WindMovement ("_WIND_WindMovement", Vector) = (0,0,0,0)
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
    float4 _AlbedoColor;
            CBUFFER_END
            struct A { float4 pos : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; };
            struct V { float4 pos : SV_POSITION; float3 n : TEXCOORD1; float2 uv : TEXCOORD0; };
            V vert(A i) { V o; o.pos = TransformObjectToHClip(i.pos.xyz); o.n = TransformObjectToWorldNormal(i.n); o.uv = i.uv; return o; }
            half4 frag(V i) : SV_Target
            {
                half4 c = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv);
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
