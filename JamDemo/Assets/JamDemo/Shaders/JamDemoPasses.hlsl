#ifndef JAMDEMO_PASSES_INCLUDED
#define JAMDEMO_PASSES_INCLUDED

// ShadowCaster / DepthOnly / DepthNormals için ortak geçişler.
// Shader, bu dosyayı include etmeden önce şunları tanımlar:
//   JAM_VERTEX_OFFSET(positionOS, uv)  -> float3 (vertex animasyonu yoksa positionOS)
//   JAM_CLIP(uv)                        -> clip() çağrısı ya da boş

float3 _LightDirection;
float3 _LightPosition;

struct JamDepthAttributes
{
    float4 positionOS : POSITION;
    float3 normalOS   : NORMAL;
    float2 uv         : TEXCOORD0;
};

struct JamDepthVaryings
{
    float4 positionCS : SV_POSITION;
    float2 uv         : TEXCOORD0;
    float3 normalWS   : TEXCOORD1;
};

JamDepthVaryings JamDepthVert(JamDepthAttributes v)
{
    JamDepthVaryings o;
    float3 positionOS = JAM_VERTEX_OFFSET(v.positionOS.xyz, v.uv);
    o.positionCS = TransformObjectToHClip(positionOS);
    o.uv = v.uv;
    o.normalWS = TransformObjectToWorldNormal(v.normalOS);
    return o;
}

JamDepthVaryings JamShadowVert(JamDepthAttributes v)
{
    JamDepthVaryings o;
    float3 positionOS = JAM_VERTEX_OFFSET(v.positionOS.xyz, v.uv);
    float3 positionWS = TransformObjectToWorld(positionOS);
    float3 normalWS = TransformObjectToWorldNormal(v.normalOS);

#if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
    float3 lightDirectionWS = normalize(_LightPosition - positionWS);
#else
    float3 lightDirectionWS = _LightDirection;
#endif

    float4 positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, lightDirectionWS));
#if UNITY_REVERSED_Z
    positionCS.z = min(positionCS.z, UNITY_NEAR_CLIP_VALUE);
#else
    positionCS.z = max(positionCS.z, UNITY_NEAR_CLIP_VALUE);
#endif

    o.positionCS = positionCS;
    o.uv = v.uv;
    o.normalWS = normalWS;
    return o;
}

half4 JamDepthFrag(JamDepthVaryings i) : SV_Target
{
    JAM_CLIP(i.uv);
    return 0;
}

half4 JamDepthNormalsFrag(JamDepthVaryings i) : SV_Target
{
    JAM_CLIP(i.uv);
    return half4(NormalizeNormalPerPixel(i.normalWS), 0.0);
}

#endif
