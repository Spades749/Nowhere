Shader "Custom/SpaceBackground"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}

        [Header(Colors)]
        _DeepSpaceColor ("Deep Space Color", Color) = (0.02, 0.02, 0.05, 1)
        _NebulaColor1 ("Nebula Color 1", Color) = (0.3, 0.1, 0.5, 1)
        _NebulaColor2 ("Nebula Color 2", Color) = (0.1, 0.3, 0.6, 1)

        [Header(Stars)]
        _StarDensity ("Star Density", Range(0, 1)) = 0.5
        _StarBrightness ("Star Brightness", Range(0, 2)) = 1
        _StarSize ("Star Size", Range(0.001, 0.01)) = 0.003
        _StarTwinkleSpeed ("Twinkle Speed", Range(0, 5)) = 1

        [Header(Nebula)]
        _NebulaScale ("Nebula Scale", Range(0.1, 5)) = 1
        _NebulaIntensity ("Nebula Intensity", Range(0, 1)) = 0.5
        _NebulaTurbulence ("Nebula Turbulence", Range(0, 5)) = 1
        _NebulaSpeed ("Nebula Speed", Range(0, 1)) = 0.1

        [Header(Parallax)]
        _ParallaxOffset ("Parallax Offset", Vector) = (0, 0, 0, 0)
        _ParallaxStrength ("Parallax Strength", Range(0, 1)) = 0.3

        [Header(Seed)]
        _Seed ("Seed", Float) = 12345
    }

    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Opaque" }
        LOD 100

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

            sampler2D _MainTex;
            float4 _MainTex_ST;

            float4 _DeepSpaceColor;
            float4 _NebulaColor1;
            float4 _NebulaColor2;

            float _StarDensity;
            float _StarBrightness;
            float _StarSize;
            float _StarTwinkleSpeed;

            float _NebulaScale;
            float _NebulaIntensity;
            float _NebulaTurbulence;
            float _NebulaSpeed;

            float2 _ParallaxOffset;
            float _ParallaxStrength;

            float _Seed;
            
            float hash(float2 p)
            {
                p = frac(p * float2(123.34, 456.21) + _Seed);
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float noise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);

                float a = hash(i);
                float b = hash(i + float2(1.0, 0.0));
                float c = hash(i + float2(0.0, 1.0));
                float d = hash(i + float2(1.0, 1.0));

                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            float fbm(float2 p)
            {
                float value = 0.0;
                float amplitude = 0.5;
                float frequency = 1.0;

                for (int i = 0; i < 5; i++)
                {
                    value += amplitude * noise(p * frequency);
                    frequency *= 2.0;
                    amplitude *= 0.5;
                }

                return value;
            }

            float stars(float2 uv, float density, float size)
            {
                float2 cellUV = frac(uv * 100.0 * density);
                float2 cellID = floor(uv * 100.0 * density);

                float starHash = hash(cellID);

                if (starHash > 0.95)
                {
                    float2 starPos = float2(hash(cellID + 0.1), hash(cellID + 0.2));
                    float dist = distance(cellUV, starPos);

                    float twinkle = sin(_Time.y * _StarTwinkleSpeed + starHash * 6.28) * 0.5 + 0.5;
                    twinkle = twinkle * 0.3 + 0.7;

                    float star = 1.0 - smoothstep(0.0, size, dist);
                    star = pow(star, 3.0) * twinkle;

                    return star * (starHash * 0.5 + 0.5);
                }

                return 0.0;
            }

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 uv = i.uv + (_ParallaxOffset * _ParallaxStrength);

                float4 color = _DeepSpaceColor;

                float2 nebulaUV = uv * _NebulaScale + _Time.y * _NebulaSpeed * 0.1;
                float nebula1 = fbm(nebulaUV * _NebulaTurbulence);
                float nebula2 = fbm(nebulaUV * _NebulaTurbulence * 1.5 + float2(100, 100));

                float4 nebulaColor = lerp(_NebulaColor1, _NebulaColor2, nebula2);
                nebulaColor.a = nebula1 * _NebulaIntensity;

                color = lerp(color, nebulaColor, nebulaColor.a);

                float distantStars = stars(uv * 0.5, _StarDensity * 2.0, _StarSize * 0.3);
                color.rgb += distantStars * 0.3 * _StarBrightness;

                float closeStars = stars(uv + _ParallaxOffset * 0.1, _StarDensity, _StarSize);
                color.rgb += closeStars * _StarBrightness;

                float veryCloseStars = stars(uv + _ParallaxOffset * 0.2, _StarDensity * 0.3, _StarSize * 2.0);
                color.rgb += veryCloseStars * _StarBrightness * 1.5;

                return color;
            }
            ENDCG
        }
    }
}