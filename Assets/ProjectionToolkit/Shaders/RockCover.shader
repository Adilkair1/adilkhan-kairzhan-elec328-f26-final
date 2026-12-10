Shader "ELEC328/RockCover"
{
    Properties
    {
        _CoverColor ("Cover Color", Color) = (1,1,1,1)
        _Amount ("Amount", Range(0,1)) = 0.5
        _MinY ("Rock Bottom Y", Float) = 0
        _MaxY ("Rock Top Y", Float) = 5
        _FromBottom ("From Bottom", Range(0,1)) = 0
        _Sparkle ("Sparkle", Range(0,1)) = 0
        _Flowers ("Flowers", Range(0,1)) = 0
        _Variety ("Variety", Range(0,1)) = 0
        _Reveal ("Reveal", Float) = 2
        _ScanWidth ("Scan Width", Range(0,0.2)) = 0.05
        _ScanColor ("Scan Color", Color) = (0.6,0.9,1,1)
        _Split ("Split", Range(0,1)) = 0
        _SplitA ("Split Spring", Color) = (0.4,0.7,0.35,1)
        _SplitB ("Split Summer", Color) = (0.3,0.6,0.24,1)
        _SplitC ("Split Fall", Color) = (0.85,0.47,0.17,1)
        _SplitD ("Split Winter", Color) = (0.96,0.97,0.98,1)
        _SplitAxis ("Split Axis", Vector) = (1,0,0,0)
        _SplitMin ("Split Min", Float) = 0
        _SplitMax ("Split Max", Float) = 1
        _NoiseScale ("Noise Scale", Float) = 4
        _NoiseStrength ("Noise Strength", Range(0,0.5)) = 0.1
        _EdgeWidth ("Edge Width", Range(0,0.2)) = 0.03
        _ShadowWidth ("Shadow Width", Range(0,0.1)) = 0.02
    }
    SubShader
    {
        Tags { "RenderType"="TransparentCutout" "Queue"="AlphaTest" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "Unlit"
            Cull Off
            ZWrite On

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _CoverColor;
                float _Amount;
                float _MinY;
                float _MaxY;
                float _FromBottom;
                float _Sparkle;
                float _Flowers;
                float _Variety;
                float _Reveal;
                float _ScanWidth;
                float4 _ScanColor;
                float _Split;
                float4 _SplitA;
                float4 _SplitB;
                float4 _SplitC;
                float4 _SplitD;
                float4 _SplitAxis;
                float _SplitMin;
                float _SplitMax;
                float _NoiseScale;
                float _NoiseStrength;
                float _EdgeWidth;
                float _ShadowWidth;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; };

            Varyings vert (Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                return o;
            }

            float hash21(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }

            float valueNoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float a = hash21(i);
                float b = hash21(i + float2(1, 0));
                float c = hash21(i + float2(0, 1));
                float d = hash21(i + float2(1, 1));
                float2 u = f * f * (3 - 2 * f);
                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
            }

            half4 frag (Varyings i) : SV_Target
            {
                float height = saturate((i.positionWS.y - _MinY) / max(_MaxY - _MinY, 1e-4));
                float2 np = float2(i.positionWS.x + i.positionWS.z, i.positionWS.y) * _NoiseScale * 0.3;
                float n = valueNoise(np) * 0.75 + valueNoise(np * 3.1) * 0.25 - 0.5;

                float scan = height + n * 0.04 - _Reveal;
                if (scan > _ScanWidth) return half4(0, 0, 0, 1);
                if (scan > 0)
                {
                    float glow = 1 - scan / max(_ScanWidth, 1e-4);
                    return half4(_ScanColor.rgb * (0.6 + 1.4 * glow), 1);
                }

                float h = lerp(height, 1 - height, _FromBottom);
                float coverLine = lerp(1.1, -0.1, _Amount);
                float d = h + n * _NoiseStrength * 2 - coverLine;

                clip(d + _ShadowWidth);

                float3 col = _CoverColor.rgb * (0.9 + 0.2 * valueNoise(np * 2.0));
                float edge = 1 - saturate(d / max(_EdgeWidth, 1e-4));
                col += col * 0.35 * edge;

                float tintPick = valueNoise(np * 1.3 + 11.7);
                float3 tint = lerp(float3(0.62, 0.48, 0.36), float3(1.25, 1.1, 0.6), tintPick);
                col = lerp(col, col * tint, _Variety);

                float2 cell = floor(np * 18.0);
                float pick = hash21(cell);
                float flower = step(1 - 0.08 * _Flowers, pick) * step(0.02, d);
                float3 petal = hash21(cell + 7.3) > 0.5 ? float3(1.0, 0.62, 0.8) : float3(1.0, 0.9, 0.35);
                col = lerp(col, petal * (_CoverColor.r + _CoverColor.g + _CoverColor.b) / 1.6, flower);

                float u = saturate((dot(i.positionWS.xz, _SplitAxis.xy) - _SplitMin) / max(_SplitMax - _SplitMin, 1e-4));
                float band = min(floor(u * 4), 3);
                float3 bandCol = band < 0.5 ? _SplitA.rgb : (band < 1.5 ? _SplitB.rgb : (band < 2.5 ? _SplitC.rgb : _SplitD.rgb));
                bandCol *= 0.9 + 0.2 * valueNoise(np * 2.0);
                float seam = step(0.98, frac(u * 4)) + step(frac(u * 4), 0.02);
                bandCol = lerp(bandCol, bandCol * 0.35, saturate(seam) * step(0.001, _Split));
                col = lerp(col, bandCol, saturate(_Split * 4 - band));

                float twinkle = step(0.97, hash21(cell + floor(_Time.y * 3.0)));
                col = lerp(col, float3(1, 1, 1) * 1.5, twinkle * _Sparkle * _CoverColor.r * (1 - _Split));

                if (d < 0) col = _CoverColor.rgb * 0.55;

                return half4(col, 1);
            }
            ENDHLSL
        }
    }
}
