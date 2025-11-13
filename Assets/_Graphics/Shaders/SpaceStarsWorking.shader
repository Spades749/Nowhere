Shader "Custom/SpaceStarsWorking"
{
    Properties
    {
        _DeepSpaceColor ("Deep Space Color", Color) = (0.02, 0.02, 0.05, 1)
        _StarColor ("Star Color", Color) = (1, 1, 1, 1)
        _StarDensity ("Star Density", Range(0, 1)) = 0.5
        _StarBrightness ("Star Brightness", Range(0, 5)) = 2
        _Seed ("Seed", Float) = 12345
        _ParallaxOffset ("Parallax Offset", Vector) = (0, 0, 0, 0)
        _ParallaxStrength ("Parallax Strength", Range(0, 1)) = 0.3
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

            float4 _DeepSpaceColor;
            float4 _StarColor;
            float _StarDensity;
            float _StarBrightness;
            float _Seed;
            float2 _ParallaxOffset;
            float _ParallaxStrength;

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
                float2 uv = i.uv + (_ParallaxOffset * _ParallaxStrength);

                float4 color = _DeepSpaceColor;

                // ✅ 3 COUCHES D'ÉTOILES DE TAILLES DIFFÉRENTES

                // COUCHE 1 : Petites étoiles nombreuses
                float2 grid1 = uv * 80.0;
                float2 id1 = floor(grid1);
                float2 cell1 = frac(grid1);
                float h1 = hash(id1);

                if (h1 > 0.7) // 30% de cellules ont une étoile
                {
                    float2 pos1 = float2(hash(id1 + 0.1), hash(id1 + 0.2));
                    float d1 = distance(cell1, pos1);
                    float star1 = 1.0 - smoothstep(0.0, 0.02, d1);
                    star1 = pow(star1, 2.0);

                    // Scintillement
                    float twinkle1 = sin(_Time.y * 3.0 + h1 * 6.28) * 0.3 + 0.7;

                    color.rgb += _StarColor.rgb * star1 * twinkle1 * _StarBrightness * 0.6;
                }

                // COUCHE 2 : Étoiles moyennes
                float2 grid2 = uv * 40.0;
                float2 id2 = floor(grid2);
                float2 cell2 = frac(grid2);
                float h2 = hash(id2 + 100.0);

                if (h2 > 0.8) // 20% de cellules
                {
                    float2 pos2 = float2(hash(id2 + 0.3), hash(id2 + 0.4));
                    float d2 = distance(cell2, pos2);
                    float star2 = 1.0 - smoothstep(0.0, 0.04, d2);
                    star2 = pow(star2, 1.5);

                    float twinkle2 = sin(_Time.y * 2.0 + h2 * 6.28) * 0.4 + 0.6;

                    color.rgb += _StarColor.rgb * star2 * twinkle2 * _StarBrightness;
                }

                // COUCHE 3 : Grosses étoiles rares
                float2 grid3 = uv * 20.0;
                float2 id3 = floor(grid3);
                float2 cell3 = frac(grid3);
                float h3 = hash(id3 + 200.0);

                if (h3 > 0.9) // 10% de cellules
                {
                    float2 pos3 = float2(hash(id3 + 0.5), hash(id3 + 0.6));
                    float d3 = distance(cell3, pos3);
                    float star3 = 1.0 - smoothstep(0.0, 0.08, d3);
                    star3 = pow(star3, 1.2);

                    float twinkle3 = sin(_Time.y * 1.5 + h3 * 6.28) * 0.5 + 0.5;

                    color.rgb += _StarColor.rgb * star3 * twinkle3 * _StarBrightness * 1.5;
                }

                return color;
            }
            ENDCG
        }
    }
}