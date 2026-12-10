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
        _SplitEdges ("Split Edges", Vector) = (0.25,0.5,0.75,0)
        _Night ("Night", Range(0,1)) = 0
        _Piste ("Piste", Range(0,1)) = 0
        _PisteWidth ("Piste Width", Float) = 1.9
        _RunA ("Run Start", Vector) = (0,0,0,0)
        _RunB ("Run End", Vector) = (0,0,0,0)
        _Avalanche ("Avalanche", Range(0,1)) = 0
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
                float4 _SplitEdges;
                float _Night;
                float _Piste;
                float _PisteWidth;
                float4 _RunA;
                float4 _RunB;
                float _Avalanche;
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

            float4 leafLitter(float2 p, float3 baseCol)
            {
                float2 g = p * 3.0;
                float2 id = floor(g);
                float3 col = baseCol * 0.45;
                float cover = 0;
                for (int y = -1; y <= 1; y++)
                {
                    for (int x = -1; x <= 1; x++)
                    {
                        float2 c = id + float2(x, y);
                        float2 center = c + float2(hash21(c + 1.7), hash21(c + 4.1));
                        float ang = hash21(c + 8.3) * 6.2831853;
                        float2 q = g - center;
                        float cs = cos(ang);
                        float sn = sin(ang);
                        float2 r = float2(cs * q.x + sn * q.y, -sn * q.x + cs * q.y);
                        float shape = r.x * r.x / 0.36 + (r.y * r.y) / (0.08 * (1.0 - 0.6 * saturate(abs(r.x) / 0.6)) + 0.005);
                        float m = 1 - smoothstep(0.75, 1.0, shape);
                        float pick = hash21(c + 2.9);
                        float3 lc = pick < 0.3 ? float3(0.80, 0.27, 0.12) : (pick < 0.6 ? float3(0.92, 0.52, 0.16) : (pick < 0.85 ? float3(0.96, 0.78, 0.28) : float3(0.55, 0.34, 0.18)));
                        lc *= 0.8 + 0.4 * hash21(c + 5.5);
                        col = lerp(col, lc, m);
                        cover = max(cover, m);
                    }
                }
                return float4(col, cover);
            }

            half4 frag (Varyings i) : SV_Target
            {
                float3 wp = i.positionWS;
                float3 an = abs(normalize(cross(ddy(wp), ddx(wp))));
                float2 plane = an.y >= max(an.x, an.z) ? wp.xz : (an.x >= an.z ? wp.zy : wp.xy);
                float height = saturate((wp.y - _MinY) / max(_MaxY - _MinY, 1e-4));
                float2 np = plane * _NoiseScale * 0.3;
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
                float dCover = h + n * _NoiseStrength * 2 - coverLine;

                float3 ab = _RunB.xyz - _RunA.xyz;
                float runT = saturate(dot(wp - _RunA.xyz, ab) / max(dot(ab, ab), 1e-4));
                float runDist = length(wp - (_RunA.xyz + ab * runT));
                float pisteEdge = runDist / max(_PisteWidth, 1e-3);
                float dPiste = (1 - pisteEdge) * 0.5 + n * 0.12;
                dPiste = min(dPiste, (_Piste * 1.2 - runT) * 1.5);
                dPiste = _Piste > 0.001 ? dPiste : -1;

                float dAval = height + n * 0.15 - lerp(1.15, -0.15, _Avalanche);

                float d = max(dCover, max(dPiste, dAval));

                float4 leaves = leafLitter(np, _CoverColor.rgb);
                clip(d + _ShadowWidth - 0.1 * _Variety * (1 - leaves.a));

                float3 col = _CoverColor.rgb * (0.9 + 0.2 * valueNoise(np * 2.0));
                float edge = 1 - saturate(d / max(_EdgeWidth, 1e-4));
                col += col * 0.35 * edge;

                float pisteMain = step(max(dCover, dAval), dPiste) * step(0, dPiste);
                col *= lerp(float3(1, 1, 1), float3(0.84, 0.9, 1.0), smoothstep(0.5, 1.0, pisteEdge) * pisteMain);

                float2 cell = floor(np * 18.0);
                float pick = hash21(cell);
                float flower = step(1 - 0.08 * _Flowers, pick) * step(0.02, d);
                float3 petal = hash21(cell + 7.3) > 0.5 ? float3(1.0, 0.62, 0.8) : float3(1.0, 0.9, 0.35);
                col = lerp(col, petal * (_CoverColor.r + _CoverColor.g + _CoverColor.b) / 1.6, flower);

                col = lerp(col, leaves.rgb * (1 - _Night), _Variety);

                float twinkle = step(0.97, hash21(cell + floor(_Time.y * 3.0)));

                float u = saturate((dot(wp.xz, _SplitAxis.xy) - _SplitMin) / max(_SplitMax - _SplitMin, 1e-4));
                float band = u < _SplitEdges.x ? 0 : (u < _SplitEdges.y ? 1 : (u < _SplitEdges.z ? 2 : 3));
                float lo = band < 0.5 ? 0 : (band < 1.5 ? _SplitEdges.x : (band < 2.5 ? _SplitEdges.y : _SplitEdges.z));
                float hi = band < 0.5 ? _SplitEdges.x : (band < 1.5 ? _SplitEdges.y : (band < 2.5 ? _SplitEdges.z : 1));
                float shade = 0.85 + 0.3 * valueNoise(np * 2.0);
                float fp = hash21(floor(np * 14.0) + 3.3);

                float3 spring = float3(0.55, 0.78, 0.42) * shade;
                spring = lerp(spring, _SplitA.rgb, step(0.45, fp));
                spring = lerp(spring, float3(1, 1, 1), step(0.9, fp));

                float blades = valueNoise(float2(np.x * 22.0, np.y * 3.0));
                float3 summer = _SplitB.rgb * (0.75 + 0.5 * blades);
                summer = lerp(summer, float3(1.0, 0.88, 0.3), step(0.94, fp));

                float3 fall = leafLitter(np + 17.0, _SplitC.rgb * 0.8).rgb;

                float3 winter = _SplitD.rgb * shade;
                winter = lerp(winter, float3(1.5, 1.5, 1.5), twinkle);

                float3 bandCol = band < 0.5 ? spring : (band < 1.5 ? summer : (band < 2.5 ? fall : winter));
                float seamDist = min(band > 0.5 ? u - lo : 1, band < 2.5 ? hi - u : 1);
                bandCol = lerp(bandCol, bandCol * 0.3, (1 - smoothstep(0.0, 0.008, seamDist)) * step(0.001, _Split));
                bandCol *= 1 - _Night;
                col = lerp(col, bandCol, saturate(_Split * 4 - band));

                col = lerp(col, float3(1, 1, 1) * 1.5, twinkle * _Sparkle * _CoverColor.r * (1 - _Split));

                if (d < 0) col = lerp(_CoverColor.rgb * 0.55, col, leaves.a * _Variety);

                return half4(col, 1);
            }
            ENDHLSL
        }
    }
}
