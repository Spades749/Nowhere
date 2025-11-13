Shader "Debug/GridTest"
{
    Properties
    {
        _BackgroundColor ("Background", Color) = (0.02, 0.02, 0.05, 1)
        _GridColor ("Grid Color", Color) = (1, 1, 1, 1)
        _GridSize ("Grid Size", Float) = 10
    }

    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Opaque" }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            float4 _BackgroundColor;
            float4 _GridColor;
            float _GridSize;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 gridUV = i.uv * _GridSize;
                float2 gridCell = frac(gridUV);

                // Dessiner des lignes de grille
                float grid = step(0.95, gridCell.x) + step(0.95, gridCell.y);
                grid = saturate(grid);

                return lerp(_BackgroundColor, _GridColor, grid);
            }
            ENDCG
        }
    }
}