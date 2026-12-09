// Vertex wave: vertex'leri sinüsle oynatarak bayrak dalgası. Direk tarafı (uv.x = 0) sabit.
Shader "JamDemo/FlagWave"
{
    Properties
    {
        _BaseMap ("Texture", 2D) = "white" {}
        _BaseColor ("Tint", Color) = (1, 1, 1, 1)
        _Amplitude ("Amplitude", Range(0, 2)) = 0.6
        _Frequency ("Frequency", Range(0, 20)) = 7
        _Speed ("Speed", Range(0, 20)) = 5
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }
        Cull Off

        HLSLINCLUDE
        #include "JamDemoCommon.hlsl"

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            float _Amplitude;
            float _Frequency;
            float _Speed;
        CBUFFER_END

        float WavePhase(float2 uv)
        {
            return _Time.y * _Speed - uv.x * _Frequency;
        }

        // Plane mesh'i yerel Y ekseni boyunca (normal yönü) itilir; uv.x ile genlik artar.
        float3 WaveOffset(float3 positionOS, float2 uv)
        {
            positionOS.y += sin(WavePhase(uv)) * _Amplitude * uv.x;
            return positionOS;
        }

        #define JAM_VERTEX_OFFSET(positionOS, uv) WaveOffset(positionOS, uv)
        #define JAM_CLIP(uv)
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
                half shade        : TEXCOORD3;
                half fogFactor    : TEXCOORD4;
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                float3 positionOS = WaveOffset(v.positionOS.xyz, v.uv);
                VertexPositionInputs pos = GetVertexPositionInputs(positionOS);
                o.positionCS = pos.positionCS;
                o.positionWS = pos.positionWS;
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.uv = TRANSFORM_TEX(v.uv, _BaseMap);
                // Kıvrımlara sahte gölge: dalganın eğimine göre koyulaştır.
                o.shade = 0.8 + 0.2 * cos(WavePhase(v.uv));
                o.fogFactor = ComputeFogFactor(pos.positionCS.z);
                return o;
            }

            half4 frag(Varyings i, bool isFrontFace : SV_IsFrontFace) : SV_Target
            {
                half4 tex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv) * _BaseColor;
                float3 normalWS = normalize(i.normalWS) * (isFrontFace ? 1.0 : -1.0);
                half3 color = JamSimpleLighting(tex.rgb, normalWS, i.positionWS) * i.shade;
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
