Shader "Custom/SpaceBackgroundStars"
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
                float2 uv = i.uv + (_ParallaxOffset * _ParallaxStrength);

                float4 color = _DeepSpaceColor;

                // ✅ PLUS D'ÉTOILES : grille plus dense
                float2 gridUV = uv * 100.0; // 100x100 au lieu de 50x50
                float2 gridID = floor(gridUV);
                float2 gridCell = frac(gridUV);

                float h = hash(gridID);

                // ✅ SEUIL PLUS BAS : plus d'étoiles générées
                float threshold = 1.0 - (_StarDensity * 0.3); // Beaucoup plus d'étoiles

                if (h > threshold)
                {
                    float2 starPos = float2(hash(gridID + 0.1), hash(gridID + 0.2));
                    float dist = distance(gridCell, starPos);

                    // ✅ ÉTOILES PLUS GROSSES ET PLUS BRILLANTES
                    float starSize = 0.05 + hash(gridID + 0.3) * 0.05; // Taille variable
                    float star = 1.0 - smoothstep(0.0, starSize, dist);
                    star = pow(star, 1.5); // Moins de falloff = plus visible

                    // ✅ SCINTILLEMENT
                    float twinkle = sin(_Time.y * 2.0 + h * 6.28) * 0.3 + 0.7;
                    star *= twinkle;

                    // ✅ VARIATION DE LUMINOSITÉ
                    float brightness = 0.5 + h * 0.5;

                    color.rgb += _StarColor.rgb * star * brightness * _StarBrightness;
                }

                return color;
            }
            ENDCG
        }
    }
}