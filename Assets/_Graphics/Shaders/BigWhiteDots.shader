Shader "Debug/BigWhiteDots"
{
    Properties
    {
        _BackgroundColor ("Background", Color) = (0.02, 0.02, 0.05, 1)
        _DotColor ("Dot Color", Color) = (1, 1, 1, 1)
        _DotSize ("Dot Size", Range(0.01, 0.2)) = 0.1
        _Seed ("Seed", Float) = 12345
        _ParallaxOffset ("Parallax Offset", Vector) = (0, 0, 0, 0)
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
            float4 _DotColor;
            float _DotSize;
            float _Seed;
            float2 _ParallaxOffset;

            float hash(float2 p)
            {
                return frac(sin(dot(p, float2(127.1, 311.7)) + _Seed) * 43758.5453);
            }

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float4 color = _BackgroundColor;

                // ✅ GRILLE SIMPLE : 10x10
                float2 gridUV = i.uv * 10.0;
                float2 gridID = floor(gridUV);
                float2 gridCell = frac(gridUV);

                // ✅ POSITION DU POINT AU CENTRE DE CHAQUE CELLULE
                float2 dotPos = float2(0.5, 0.5);

                // ✅ DISTANCE AU CENTRE
                float dist = distance(gridCell, dotPos);

                // ✅ DESSINER UN GROS POINT BLANC SI ON EST PROCHE DU CENTRE
                if (dist < _DotSize)
                {
                    color = _DotColor;
                }

                return color;
            }
            ENDCG
        }
    }
}