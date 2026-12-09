#ifndef JAMDEMO_COMMON_INCLUDED
#define JAMDEMO_COMMON_INCLUDED

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

// Basit hash + value noise + fbm. Doku gerektirmez.
float JamHash(float2 p)
{
    p = frac(p * float2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return frac(p.x * p.y);
}

float JamValueNoise(float2 p)
{
    float2 i = floor(p);
    float2 f = frac(p);
    float a = JamHash(i);
    float b = JamHash(i + float2(1, 0));
    float c = JamHash(i + float2(0, 1));
    float d = JamHash(i + float2(1, 1));
    float2 u = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
}

float JamFbm(float2 p)
{
    float v = 0.0;
    float amp = 0.5;
    for (int i = 0; i < 4; i++)
    {
        v += amp * JamValueNoise(p);
        p *= 2.0;
        amp *= 0.5;
    }
    return saturate(v / 0.9375);
}

// Ana ışık (Lambert + gölge) + ortam (SH). Ders için bilerek basit.
half3 JamSimpleLighting(half3 albedo, float3 normalWS, float3 positionWS)
{
    float4 shadowCoord = TransformWorldToShadowCoord(positionWS);
    Light mainLight = GetMainLight(shadowCoord);
    half ndl = saturate(dot(normalWS, mainLight.direction));
    half3 direct = mainLight.color * (ndl * mainLight.shadowAttenuation * mainLight.distanceAttenuation);
    half3 ambient = SampleSH(normalWS);
    return albedo * (direct + ambient);
}

#endif
