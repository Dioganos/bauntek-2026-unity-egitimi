// Parçacıklar için additive, yumuşak yuvarlak sprite. Doku gerektirmez; renk vertex color'dan gelir.
Shader "JamDemo/ParticleAdditive"
{
    Properties
    {
        [HDR] _BaseColor ("Tint", Color) = (2, 2, 2, 1)
        _Softness ("Softness", Range(0.01, 0.5)) = 0.3
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Blend One One
        ZWrite Off
        Cull Off

        Pass
        {
            Name "Unlit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half _Softness;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 color       : COLOR;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color       : COLOR;
                float2 uv         : TEXCOORD0;
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.color = v.color;
                o.uv = v.uv;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                half d = length(i.uv - 0.5);
                half mask = 1.0 - smoothstep(0.5 - _Softness, 0.5, d);
                half3 color = i.color.rgb * _BaseColor.rgb * mask * i.color.a;
                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }

    FallBack Off
}
