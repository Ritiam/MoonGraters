// Stylized toon shader for the cheese game asset sheet.
// Works in the Built-in pipeline and in URP: the pass has no LightMode tag and gets its
// light from globals that CheeseStyleGlobals sets (_CS_LightDir, _CS_LightColor, _CS_AmbientColor).
Shader "CheeseStyle/StylizedToon"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (1,1,1,1)
        _ShadowColor ("Shadow Color", Color) = (0.6,0.55,0.75,1)
        _Bands ("Bands (0 = smooth)", Float) = 2
        _BandSoftness ("Band Softness", Range(0.001,1)) = 0.1
        _ShadingStrength ("Shading Strength", Range(0,1)) = 1
        _RimColor ("Rim Color", Color) = (1,1,1,1)
        _RimStrength ("Rim Strength", Range(0,2)) = 0.3
        _RimPower ("Rim Power", Range(0.5,8)) = 3
        _SpecStrength ("Spec Strength", Range(0,2)) = 0.2
        _SpecSize ("Spec Exponent", Range(2,256)) = 32
        _GrainStrength ("Grain Strength", Range(0,0.5)) = 0
        _GrainScale ("Grain Pixel Size", Range(0.5,8)) = 1.5
        _BlotchStrength ("Paint Blotch Strength", Range(0,0.5)) = 0
        _BlotchScale ("Paint Blotch Scale", Float) = 3
        [HDR] _EmissionColor ("Emission", Color) = (0,0,0,1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            float4 _BaseColor, _ShadowColor, _RimColor, _EmissionColor;
            float _Bands, _BandSoftness, _ShadingStrength, _RimStrength, _RimPower;
            float _SpecStrength, _SpecSize, _GrainStrength, _GrainScale, _BlotchStrength, _BlotchScale;

            float4 _CS_LightDir;      // direction TOWARD the light (world)
            float4 _CS_LightColor;
            float4 _CS_AmbientColor;  // tints the shadow side

            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; };
            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 wPos : TEXCOORD0;
                float3 wNormal : TEXCOORD1;
                float4 screenPos : TEXCOORD2;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.wPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.wNormal = UnityObjectToWorldNormal(v.normal);
                o.screenPos = ComputeScreenPos(o.pos);
                return o;
            }

            float hash13(float3 p)
            {
                p = frac(p * 0.1031);
                p += dot(p, p.zyx + 31.32);
                return frac((p.x + p.y) * p.z);
            }

            float valueNoise(float3 p)
            {
                float3 i = floor(p);
                float3 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float n000 = hash13(i);
                float n100 = hash13(i + float3(1,0,0));
                float n010 = hash13(i + float3(0,1,0));
                float n110 = hash13(i + float3(1,1,0));
                float n001 = hash13(i + float3(0,0,1));
                float n101 = hash13(i + float3(1,0,1));
                float n011 = hash13(i + float3(0,1,1));
                float n111 = hash13(i + float3(1,1,1));
                return lerp(lerp(lerp(n000, n100, f.x), lerp(n010, n110, f.x), f.y),
                            lerp(lerp(n001, n101, f.x), lerp(n011, n111, f.x), f.y), f.z);
            }

            float3 ViewDir(float3 wPos)
            {
                // Orthographic camera: view direction is the same everywhere
                if (unity_OrthoParams.w > 0.5) return normalize(UNITY_MATRIX_V[2].xyz);
                return normalize(_WorldSpaceCameraPos - wPos);
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float3 N = normalize(i.wNormal);
                float3 L = _CS_LightDir.xyz;
                L = dot(L, L) < 1e-4 ? normalize(float3(0.4, 0.8, -0.5)) : normalize(L);
                float3 V = ViewDir(i.wPos);
                float3 lightCol = _CS_LightColor.a > 0.001 ? _CS_LightColor.rgb : float3(1,1,1);
                float3 amb = _CS_AmbientColor.a > 0.001 ? _CS_AmbientColor.rgb : float3(1,1,1);

                // Diffuse: smooth (clay) or banded (cel / gouache)
                float ndl = dot(N, L);
                float hl = saturate(ndl * 0.5 + 0.5);
                float smoothLit = smoothstep(0.15, 0.95, hl);
                float b = max(_Bands, 1.0);
                float x = hl * b;
                float fl = floor(x);
                float s = _BandSoftness * 0.5;
                float banded = saturate((fl + smoothstep(0.5 - s, 0.5 + s, x - fl)) / b);
                float isBanded = step(0.5, _Bands);
                float lit = lerp(smoothLit, banded, isBanded);

                float3 baseC = _BaseColor.rgb;
                float3 col = lerp(_ShadowColor.rgb * amb, baseC * lightCol, lit);
                col = lerp(baseC, col, _ShadingStrength);

                // Specular highlight
                float3 H = normalize(L + V);
                float spec = pow(saturate(dot(N, H)), _SpecSize);
                spec = lerp(spec, smoothstep(0.45, 0.55, spec), isBanded);
                col += spec * _SpecStrength * lightCol * step(0.0, ndl);

                // Rim light
                float rim = pow(1.0 - saturate(dot(N, V)), _RimPower);
                rim = lerp(rim, smoothstep(0.45, 0.55, rim), isBanded);
                col += _RimColor.rgb * rim * _RimStrength * saturate(hl * 1.5);

                // Paper / print grain (screen space) + paint blotches (world space)
                float2 sp = (i.screenPos.xy / max(i.screenPos.w, 1e-5)) * _ScreenParams.xy / max(_GrainScale, 0.5);
                float grain = hash13(float3(floor(sp), 7.0)) - 0.5;
                float blotch = valueNoise(i.wPos * _BlotchScale) - 0.5;
                col *= 1.0 + grain * _GrainStrength * 2.0 + blotch * _BlotchStrength * 2.0;

                col += _EmissionColor.rgb;
                return fixed4(col, 1.0);
            }
            ENDCG
        }
    }
    FallBack Off
}
