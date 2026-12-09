// Su: vertex dalgası, kayan iki prosedürel normal katmanı, Scene Depth ile kıyı köpüğü, Fresnel ile kenar parlaması.
// Kamera Depth Texture'ı gerekir (URP Asset > Depth Texture ya da kamerada override).
Shader "JamDemo/Water"
{
    Properties
    {
        _ShallowColor ("Shallow Color", Color) = (0.2, 0.8, 0.85, 0.55)
        _DeepColor ("Deep Color", Color) = (0.02, 0.16, 0.38, 0.92)
        _DepthDistance ("Depth Distance", Range(0.05, 5)) = 1.2
        _FoamColor ("Foam Color", Color) = (1, 1, 1, 1)
        _FoamDistance ("Foam Distance", Range(0.01, 1.5)) = 0.25
        _FoamNoiseScale ("Foam Noise Scale", Float) = 5
        [HDR] _FresnelColor ("Fresnel Color", Color) = (0.6, 0.85, 1.1, 1)
        _FresnelPower ("Fresnel Power", Range(0.5, 8)) = 3
        _WaveHeight ("Wave Height", Range(0, 0.5)) = 0.06
        _WaveLength ("Wave Length", Range(0.2, 10)) = 2.6
        _WaveSpeed ("Wave Speed", Range(0, 5)) = 0.8
        _NormalScale ("Normal Scale", Float) = 1.8
        _NormalStrength ("Normal Strength", Range(0, 1)) = 0.25
        _NormalSpeed ("Normal Speed (xy: katman 1, zw: katman 2)", Vector) = (0.18, 0.06, -0.1, 0.14)
        _SpecularPower ("Specular Power", Range(8, 512)) = 160
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        HLSLINCLUDE
        #include "JamDemoCommon.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _ShallowColor;
            half4 _DeepColor;
            float _DepthDistance;
            half4 _FoamColor;
            float _FoamDistance;
            float _FoamNoiseScale;
            half4 _FresnelColor;
            half _FresnelPower;
            float _WaveHeight;
            float _WaveLength;
            float _WaveSpeed;
            float _NormalScale;
            float _NormalStrength;
            float4 _NormalSpeed;
            half _SpecularPower;
        CBUFFER_END

        // İki sinüs dalgası, dünya uzayında. Eğim analitik: normal ucuz hesaplanır.
        float WaveHeightWS(float2 xz, out float2 slope)
        {
            float k = TWO_PI / _WaveLength;
            float t = _Time.y * _WaveSpeed;
            float2 d1 = float2(0.96, 0.28);
            float2 d2 = float2(-0.45, 0.89);
            float p1 = k * (dot(d1, xz) - t);
            float p2 = 1.9 * k * (dot(d2, xz) - 0.8 * t);
            float a2 = 0.5 * _WaveHeight;
            slope = _WaveHeight * k * cos(p1) * d1 + a2 * 1.9 * k * cos(p2) * d2;
            return _WaveHeight * sin(p1) + a2 * sin(p2);
        }

        float3 WaveOffsetOS(float3 positionOS)
        {
            float3 positionWS = TransformObjectToWorld(positionOS);
            float2 slope;
            positionWS.y += WaveHeightWS(positionWS.xz, slope);
            return TransformWorldToObject(positionWS);
        }

        #define JAM_VERTEX_OFFSET(positionOS, uv) WaveOffsetOS(positionOS)
        #define JAM_CLIP(uv)
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 waveNormalWS : TEXCOORD1;
                float eyeDepth    : TEXCOORD2;
                half fogFactor    : TEXCOORD3;
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                float3 positionWS = TransformObjectToWorld(v.positionOS.xyz);
                float2 slope;
                positionWS.y += WaveHeightWS(positionWS.xz, slope);

                o.positionWS = positionWS;
                o.positionCS = TransformWorldToHClip(positionWS);
                o.waveNormalWS = normalize(float3(-slope.x, 1.0, -slope.y));
                // Yüzeyin kameraya uzaklığı (view space z). Scene Depth ile aynı birimde.
                o.eyeDepth = -TransformWorldToView(positionWS).z;
                o.fogFactor = ComputeFogFactor(o.positionCS.z);
                return o;
            }

            float2 NoiseGradient(float2 p)
            {
                const float e = 0.05;
                float dx = JamValueNoise(p + float2(e, 0)) - JamValueNoise(p - float2(e, 0));
                float dy = JamValueNoise(p + float2(0, e)) - JamValueNoise(p - float2(0, e));
                return float2(dx, dy) / (2.0 * e);
            }

            half4 frag(Varyings i) : SV_Target
            {
                // 1) Kayan iki normal katmanı: farklı ölçek, yön ve hız; toplamı küçük dalgacıklar verir.
                float2 uv = i.positionWS.xz * _NormalScale;
                float2 uv2 = mul(float2x2(0.866, -0.5, 0.5, 0.866), uv) * 1.7;
                float2 gradient = NoiseGradient(uv + _Time.y * _NormalSpeed.xy)
                                + 0.7 * NoiseGradient(uv2 + _Time.y * _NormalSpeed.zw);
                float3 normalWS = normalize(i.waveNormalWS + float3(-gradient.x, 0.0, -gradient.y) * _NormalStrength);

                // 2) Scene Depth: su yüzeyi ile arkasındaki opak yüzey arasındaki mesafe.
                float2 screenUV = GetNormalizedScreenSpaceUV(i.positionCS);
                float sceneEyeDepth = LinearEyeDepth(SampleSceneDepth(screenUV), _ZBufferParams);
                float depthDiff = max(sceneEyeDepth - i.eyeDepth, 0.0);

                half4 water = lerp(_ShallowColor, _DeepColor, saturate(depthDiff / _DepthDistance));

                // 3) Işık: Lambert + Blinn-Phong parlama.
                Light mainLight = GetMainLight(TransformWorldToShadowCoord(i.positionWS));
                float3 viewDirWS = GetWorldSpaceNormalizeViewDir(i.positionWS);
                half ndl = saturate(dot(normalWS, mainLight.direction));
                half shadow = lerp(0.6, 1.0, mainLight.shadowAttenuation);
                half3 color = water.rgb * (mainLight.color * (0.35 + 0.65 * ndl) * shadow + SampleSH(normalWS) * 0.5);
                float3 halfDir = normalize(mainLight.direction + viewDirWS);
                half3 specular = mainLight.color * pow(saturate(dot(normalWS, halfDir)), _SpecularPower) * 2.0 * shadow;

                // 4) Fresnel: yüzeye yatay bakınca daha parlak ve daha opak.
                half fresnel = pow(1.0 - saturate(dot(normalWS, viewDirWS)), _FresnelPower);
                color += _FresnelColor.rgb * fresnel;
                half alpha = saturate(water.a + fresnel * 0.5);

                // 5) Kıyı köpüğü: derinlik farkı küçükse köpük; gürültü eşiği kenarı tırtıklı yapar.
                float foamLine = 1.0 - saturate(depthDiff / _FoamDistance);
                float foamNoise = JamValueNoise(i.positionWS.xz * _FoamNoiseScale + _Time.y * float2(0.25, 0.4));
                float foam = smoothstep(foamNoise - 0.06, foamNoise + 0.06, foamLine) * _FoamColor.a;
                color = lerp(color, _FoamColor.rgb, foam);
                alpha = max(alpha, foam);

                color += specular * (1.0 - foam);
                color = MixFog(color, i.fogFactor);
                return half4(color, alpha);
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
