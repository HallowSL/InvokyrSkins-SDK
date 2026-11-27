// Proxy for the game shader "Shader Graphs/SG_VHS_Skin" (Invokyr). Property block extracted from the game (verified). Note: _BaseColor is a TEXTURE here; _NAOS = normal/AO/smoothness pack.
// Defaults are the values of the game material "M_Red_Skin".
// The plugin swaps in the game's compiled shader by this exact name at runtime, so every property you set here
// carries over. The editor rendering below is only an approximation (albedo x tint, Lambert + ambient).
Shader "Shader Graphs/SG_VHS_Skin"
{
    Properties
    {
        _BaseColor ("_BaseColor", 2D) = "white" {}
        _NAOS ("_NAOS", 2D) = "white" {}
        _AOtweak ("_AOtweak", Float) = 0
        _AOtweak_1 ("_AOtweak_1", Float) = 1
        _Smoothtweak ("_Smoothtweak", Float) = 0
        _Smoothtweak_1 ("_Smoothtweak_1", Float) = 2
        _SSSpower ("_SSSpower", Float) = 0.01
        _normalInfluence ("_normalInfluence", Float) = 1
        _SSSColor ("_SSSColor", Color) = (1,0.03141,0,1)
        _normalStrengh ("_normalStrengh", Float) = 0.5
        _sssTweak ("_sssTweak", Range(0,1)) = 0.001
        _sssTweak1 ("_sssTweak1", Range(0,1)) = 0.1
        _smoothInSSS ("_smoothInSSS", Range(0,1)) = 0
        _AoInSSS ("_AoInSSS", Float) = 0
        _Opacity ("_Opacity", Float) = 1
        _COLOR_AlphaClip ("_COLOR_AlphaClip", Range(0,1)) = 0.5
        _COLOR_ForceClipTextureAlpha ("_COLOR_ForceClipTextureAlpha", Float) = 1
        _DamageTint ("_DamageTint", Color) = (0,0,0,0)
        _Random ("_Random", Float) = 0
        _ShrinkId ("_ShrinkId", Float) = -1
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
            TEXTURE2D(_BaseColor); SAMPLER(sampler_BaseColor);
            CBUFFER_START(UnityPerMaterial)
    float4 _BaseColor_ST;

            CBUFFER_END
            struct A { float4 pos : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; };
            struct V { float4 pos : SV_POSITION; float3 n : TEXCOORD1; float2 uv : TEXCOORD0; };
            V vert(A i) { V o; o.pos = TransformObjectToHClip(i.pos.xyz); o.n = TransformObjectToWorldNormal(i.n); o.uv = i.uv; return o; }
            half4 frag(V i) : SV_Target
            {
                half4 c = SAMPLE_TEXTURE2D(_BaseColor, sampler_BaseColor, i.uv);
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
