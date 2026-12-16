// Transparent glass for helmets, cockpits and domes: Fresnel edge plus a stylized highlight.
Shader "CheeseStyle/Glass"
{
    Properties
    {
        _GlassColor ("Tint (A = base opacity)", Color) = (0.65,0.8,1,0.15)
        _FresnelColor ("Fresnel (A = edge opacity)", Color) = (0.85,0.92,1,0.75)
        _FresnelPower ("Fresnel Power", Range(0.5,8)) = 2.5
        _HighlightStrength ("Highlight", Range(0,2)) = 0.8
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float4 _GlassColor, _FresnelColor;
            float _FresnelPower, _HighlightStrength;
            float4 _CS_LightDir;

            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; };
            struct v2f { float4 pos : SV_POSITION; float3 wPos : TEXCOORD0; float3 wNormal : TEXCOORD1; };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.wPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.wNormal = UnityObjectToWorldNormal(v.normal);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float3 N = normalize(i.wNormal);
                float3 V = unity_OrthoParams.w > 0.5 ? normalize(UNITY_MATRIX_V[2].xyz) : normalize(_WorldSpaceCameraPos - i.wPos);
                float3 L = _CS_LightDir.xyz;
                L = dot(L, L) < 1e-4 ? normalize(float3(0.4, 0.8, -0.5)) : normalize(L);

                float f = pow(1.0 - saturate(dot(N, V)), _FresnelPower);
                float spec = smoothstep(0.93, 0.965, saturate(dot(N, normalize(L + V))));

                float4 c = _GlassColor;
                c.rgb = lerp(c.rgb, _FresnelColor.rgb, f);
                c.rgb += spec * _HighlightStrength;
                c.a = saturate(c.a + f * _FresnelColor.a + spec * _HighlightStrength);
                return c;
            }
            ENDCG
        }
    }
    FallBack Off
}
