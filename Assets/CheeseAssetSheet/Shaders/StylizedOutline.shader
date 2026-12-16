// Inverted-hull outline. Used as the second material on the same renderer.
// Uses smoothed normals from UV3 (CheeseMeshes bakes them) so cube edges don't split open.
// _ScreenOffset shifts the outline in screen space, which gives the misprinted look of the retro style.
Shader "CheeseStyle/Outline"
{
    Properties
    {
        _OutlineColor ("Color", Color) = (0.1,0.08,0.15,1)
        _OutlineWidth ("Width (world units)", Float) = 0.03
        _ScreenOffset ("Screen Offset (misregistration)", Vector) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry+1" }
        Pass
        {
            Cull Front
            ZWrite On
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float4 _OutlineColor;
            float _OutlineWidth;
            float4 _ScreenOffset;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float3 smoothN : TEXCOORD3;
            };
            struct v2f { float4 pos : SV_POSITION; };

            v2f vert (appdata v)
            {
                v2f o;
                float3 n = dot(v.smoothN, v.smoothN) > 0.01 ? v.smoothN : v.normal;
                float3 wPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                float3 wN = normalize(UnityObjectToWorldNormal(n));
                wPos += wN * _OutlineWidth;
                o.pos = mul(UNITY_MATRIX_VP, float4(wPos, 1.0));
                o.pos.xy += _ScreenOffset.xy * o.pos.w;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target { return _OutlineColor; }
            ENDCG
        }
    }
    FallBack Off
}
