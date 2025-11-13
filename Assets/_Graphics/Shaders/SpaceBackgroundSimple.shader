Shader "Custom/SpaceBackgroundSimple"
{
    Properties
    {
        _DeepSpaceColor ("Deep Space Color", Color) = (0.02, 0.02, 0.05, 1)
        _StarColor ("Star Color", Color) = (1, 1, 1, 1)
        _StarDensity ("Star Density", Range(0, 1)) = 0.5
        _StarSize ("Star Size", Range(0.001, 0.01)) = 0.003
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
            float _StarSize;
            float _Seed;
            float2 _ParallaxOffset;
            float _ParallaxStrength;

            // Hash simple
            float hash(float2 p)
            {
                float h = dot(p, float2(127.1, 311.7));
                return frac(sin(h + _Seed) * 43758.5453123);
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
                // Appliquer le parallax
                float2 uv = i.uv + (_ParallaxOffset * _ParallaxStrength);

                // Couleur de base
                float4 color = _DeepSpaceColor;

                // Grille pour les étoiles
                float2 gridUV = uv * 50.0; // 50x50 grid
                float2 gridID = floor(gridUV);
                float2 gridCell = frac(gridUV);

                // Hash pour cette cellule
                float h = hash(gridID);

                // Seuil pour créer des étoiles
                if (h > (1.0 - _StarDensity))
                {
                    // Position de l'étoile dans la cellule
                    float2 starPos = float2(hash(gridID + 0.1), hash(gridID + 0.2));

                    // Distance au centre de l'étoile
                    float dist = distance(gridCell, starPos);

                    // Dessiner l'étoile
                    float star = 1.0 - smoothstep(0.0, _StarSize * 10.0, dist);
                    star = pow(star, 2.0);

                    // Ajouter à la couleur
                    color.rgb += _StarColor.rgb * star * (h * 0.5 + 0.5);
                }

                return color;
            }
            ENDCG
        }
    }
}