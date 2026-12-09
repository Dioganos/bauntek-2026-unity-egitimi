// Dissolve: noise + alpha clip + parlayan kenar. _Dissolve 0 = tam, 1 = yok.
Shader "JamDemo/Dissolve"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.85, 0.85, 0.9, 1)
        [HDR] _EdgeColor ("Edge Color", Color) = (4, 1.4, 0.2, 1)
        _Dissolve ("Dissolve", Range(0, 1)) = 0
        _EdgeWidth ("Edge Width", Range(0.001, 0.3)) = 0.06
        _NoiseScale ("Noise Scale", Float) = 10
    }

    SubShader
    {
        Tags { "RenderType" = "TransparentCutout" "Queue" = "AlphaTest" "RenderPipeline" = "UniversalPipeline" }
        Cull Off

        HLSLINCLUDE
        #include "JamDemoCommon.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor;
            half4 _EdgeColor;
            half _Dissolve;
            half _EdgeWidth;
            float _NoiseScale;
        CBUFFER_END

        // Noise - eşik farkı: < 0 ise piksel atılır.
        float DissolveDiff(float2 uv)
        {
            float n = JamFbm(uv * _NoiseScale);
            float threshold = _Dissolve * (1.0 + _EdgeWidth);
            return n - threshold;
        }

        #define JAM_VERTEX_OFFSET(positionOS, uv) (positionOS)
        #define JAM_CLIP(uv) clip(DissolveDiff(uv))
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fog

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                float3 positionWS : TEXCOORD2;
                half fogFactor    : TEXCOORD3;
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                VertexPositionInputs pos = GetVertexPositionInputs(v.positionOS.xyz);
                o.positionCS = pos.positionCS;
                o.positionWS = pos.positionWS;
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.uv = v.uv;
                o.fogFactor = ComputeFogFactor(pos.positionCS.z);
                return o;
            }

            half4 frag(Varyings i, bool isFrontFace : SV_IsFrontFace) : SV_Target
            {
                float diff = DissolveDiff(i.uv);
                clip(diff);

                float3 normalWS = normalize(i.normalWS) * (isFrontFace ? 1.0 : -1.0);
                half3 color = JamSimpleLighting(_BaseColor.rgb, normalWS, i.positionWS);

                // Eşiğe yakın pikseller kenar rengiyle parlar (Bloom ile güzel görünür).
                half edge = (1.0 - saturate(diff / _EdgeWidth)) * step(0.001, _Dissolve);
                color += _EdgeColor.rgb * edge;

                color = MixFog(color, i.fogFactor);
                return half4(color, 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ZTest LEqual
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex JamShadowVert
            #pragma fragment JamDepthFrag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "JamDemoPasses.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma vertex JamDepthVert
            #pragma fragment JamDepthFrag
            #include "JamDemoPasses.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            ZWrite On

            HLSLPROGRAM
            #pragma vertex JamDepthVert
            #pragma fragment JamDepthNormalsFrag
            #include "JamDemoPasses.hlsl"
            ENDHLSL
        }
    }

    FallBack Off
}
