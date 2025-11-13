Shader "Custom/SpaceBackgroundFromWorking"
{
    Properties
    {
        [Header(Colors)]
        _DeepSpaceColor ("Deep Space Color", Color) = (0.02, 0.02, 0.05, 1)
        _NebulaColor1 ("Nebula Color 1", Color) = (0.3, 0.1, 0.5, 1)
        _NebulaColor2 ("Nebula Color 2", Color) = (0.1, 0.3, 0.6, 1)
        
        [Header(Stars)]
        _StarDensity ("Star Density", Range(0, 5)) = 1
        _StarBrightness ("Star Brightness", Range(0, 5)) = 2
        _TwinkleSpeed ("Twinkle Speed", Range(0, 5)) = 1
        
        [Header(Nebula)]
        _NebulaIntensity ("Nebula Intensity", Range(0, 1)) = 0.3
        _NebulaScale ("Nebula Scale", Range(0.1, 5)) = 1
        
        [Header(System)]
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
            float4 _NebulaColor1;
            float4 _NebulaColor2;
            float _StarDensity;
            float _StarBrightness;
            float _TwinkleSpeed;
            float _NebulaIntensity;
            float _NebulaScale;
            float _Seed;
            float2 _ParallaxOffset;
            float _ParallaxStrength;
            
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
                
                // ✅ NÉBULEUSES - Utilise sin/cos comme StarsNoHash
                float2 nebulaUV = uv * _NebulaScale;
                float nebula = sin(nebulaUV.x * 3.14159 + _Seed) * cos(nebulaUV.y * 2.71828 + _Seed);
                nebula = (nebula + 1.0) * 0.5; // Normaliser entre 0 et 1
                
                float4 nebulaColor = lerp(_NebulaColor1, _NebulaColor2, nebula);
                color = lerp(color, nebulaColor, nebula * _NebulaIntensity);
                
                // ✅ ÉTOILES - COUCHE 1 : Petites étoiles denses
                float2 grid1 = uv * 40.0 * _StarDensity;
                
                // Utiliser sin/cos pour créer un pattern pseudo-aléatoire
                float pattern1 = sin(grid1.x * 12.9898 + _Seed) * cos(grid1.y * 78.233 + _Seed);
                pattern1 = abs(pattern1);
                
                // Créer des points
                float2 cellUV1 = frac(grid1);
                float2 cellID1 = floor(grid1);
                
                // Position du point basée sur sin/cos
                float2 pointPos1 = float2(
                    frac(sin(cellID1.x * 127.1 + cellID1.y * 311.7 + _Seed) * 43758.5453),
                    frac(sin(cellID1.x * 269.5 + cellID1.y * 183.3 + _Seed) * 43758.5453)
                );
                
                float dist1 = distance(cellUV1, pointPos1);
                float star1 = 1.0 - smoothstep(0.0, 0.03, dist1);
                star1 = pow(star1, 2.0);
                
                // Scintillement
                float twinkle1 = sin(_Time.y * _TwinkleSpeed + cellID1.x + cellID1.y) * 0.3 + 0.7;
                
                // Masque : seulement si le pattern est élevé
                float mask1 = step(0.92, pattern1);
                star1 *= mask1 * twinkle1;
                
                color.rgb += star1 * _StarBrightness * 0.7;
                
                // ✅ ÉTOILES - COUCHE 2 : Étoiles moyennes
                float2 grid2 = uv * 25.0 * _StarDensity;
                
                float pattern2 = sin(grid2.x * 15.234 + _Seed * 1.5) * cos(grid2.y * 92.156 + _Seed * 1.5);
                pattern2 = abs(pattern2);
                
                float2 cellUV2 = frac(grid2);
                float2 cellID2 = floor(grid2);
                
                float2 pointPos2 = float2(
                    frac(sin(cellID2.x * 157.3 + cellID2.y * 421.7 + _Seed) * 43758.5453),
                    frac(sin(cellID2.x * 389.1 + cellID2.y * 213.9 + _Seed) * 43758.5453)
                );
                
                float dist2 = distance(cellUV2, pointPos2);
                float star2 = 1.0 - smoothstep(0.0, 0.05, dist2);
                star2 = pow(star2, 1.5);
                
                float twinkle2 = sin(_Time.y * _TwinkleSpeed * 0.7 + cellID2.x * 0.5 + cellID2.y * 0.5) * 0.4 + 0.6;
                
                float mask2 = step(0.94, pattern2);
                star2 *= mask2 * twinkle2;
                
                color.rgb += star2 * _StarBrightness;
                
                // ✅ ÉTOILES - COUCHE 3 : Grosses étoiles brillantes
                float2 grid3 = uv * 12.0 * _StarDensity;
                
                float pattern3 = sin(grid3.x * 21.456 + _Seed * 2.0) * cos(grid3.y * 65.789 + _Seed * 2.0);
                pattern3 = abs(pattern3);
                
                float2 cellUV3 = frac(grid3);
                float2 cellID3 = floor(grid3);
                
                float2 pointPos3 = float2(
                    frac(sin(cellID3.x * 227.9 + cellID3.y * 531.2 + _Seed) * 43758.5453),
                    frac(sin(cellID3.x * 479.3 + cellID3.y * 323.5 + _Seed) * 43758.5453)
                );
                
                float dist3 = distance(cellUV3, pointPos3);
                float star3 = 1.0 - smoothstep(0.0, 0.08, dist3);
                star3 = pow(star3, 1.2);
                
                float twinkle3 = sin(_Time.y * _TwinkleSpeed * 0.5 + cellID3.x * 0.3 + cellID3.y * 0.3) * 0.5 + 0.5;
                
                float mask3 = step(0.96, pattern3);
                star3 *= mask3 * twinkle3;
                
                color.rgb += star3 * _StarBrightness * 1.5;
                
                return color;
            }
            ENDCG
        }
    }
}