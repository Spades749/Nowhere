using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;

[CreateAssetMenu(fileName = "UnifiedTerrainGenerator", menuName = "Nowhere/Planet Generation/Unified Terrain")]
public class UnifiedTerrainGenerator : PlanetGenerationMethod
{
    [Header("Terrain Generation")]
    [SerializeField] private float terrainScale = 50f;
    [SerializeField] private int terrainAmplitude = 30;
    [SerializeField, Range(0f, 1f)] private float groundHeightRatio = 0.6f;
    
    [Header("Terrain Layers")]
    [SerializeField] private int surfaceLayerDepth = 5;
    [SerializeField] private int dirtLayerDepth = 20;
    
    [Header("Caves (Optional)")]
    [SerializeField] private bool generateCaves = false;
    [SerializeField] private float caveFrequency = 0.03f;
    [SerializeField] private float caveThreshold = 0.65f;
    [SerializeField] private int minCaveDepth = 30;
    
    [Header("Noise Settings")]
    [SerializeField] private int octaves = 3;
    [SerializeField] private float persistence = 0.5f;
    [SerializeField] private float lacunarity = 2f;
    
    protected override async UniTask ApplyGeneration(CancellationToken cancellationToken)
    {
        Debug.Log("Generating Unified Terrain...");
        
        // Setup noise pour la hauteur du terrain
        FastNoiseLite heightNoise = new FastNoiseLite(seed);
        heightNoise.SetNoiseType(FastNoiseLite.NoiseType.OpenSimplex2);
        heightNoise.SetFrequency(1f / terrainScale);
        heightNoise.SetFractalType(FastNoiseLite.FractalType.FBm);
        heightNoise.SetFractalOctaves(octaves);
        heightNoise.SetFractalLacunarity(lacunarity);
        heightNoise.SetFractalGain(persistence);
        
        // Setup noise pour les caves (si activé)
        FastNoiseLite caveNoise = null;
        if (generateCaves)
        {
            caveNoise = new FastNoiseLite(seed + 999);
            caveNoise.SetNoiseType(FastNoiseLite.NoiseType.Perlin);
            caveNoise.SetFrequency(caveFrequency);
        }
        
        // Calcule la ligne de base du terrain
        int baseGroundLevel = Mathf.FloorToInt(PlanetHeight * groundHeightRatio);
        
        // PHASE 1 : Génération du terrain plein (sans trous)
        for (int x = 0; x < PlanetWidth; x++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            
            // Obtient la hauteur du terrain pour cette colonne
            float heightValue = heightNoise.GetNoise(x, 0);
            int terrainHeight = baseGroundLevel + Mathf.RoundToInt(heightValue * terrainAmplitude);
            
            // Limite la hauteur
            terrainHeight = Mathf.Clamp(terrainHeight, 10, PlanetHeight - 10);
            
            // Génère la colonne de bas en haut (TOUT PLEIN pour commencer)
            for (int y = 0; y < PlanetHeight; y++)
            {
                if (y > terrainHeight)
                {
                    // Au-dessus du terrain = Air
                    SetTile(x, y, TileType.Air);
                }
                else
                {
                    // En-dessous du terrain = Solide (on détermine le type)
                    TileType tileType = DetermineTileType(y, terrainHeight);
                    SetTile(x, y, tileType);
                }
            }
            
            // Yield périodiquement
            if (x % 32 == 0)
            {
                await UniTask.Delay(stepDelay, cancellationToken: cancellationToken);
            }
        }
        
        // PHASE 2 : Génération des caves (optionnel, APRÈS le terrain plein)
        if (generateCaves)
        {
            await GenerateCaves(caveNoise, cancellationToken);
        }
        
        Debug.Log("Unified Terrain generated!");
    }
    
    private async UniTask GenerateCaves(FastNoiseLite caveNoise, CancellationToken cancellationToken)
    {
        Debug.Log("Generating caves...");
        
        for (int x = 0; x < PlanetWidth; x++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            
            for (int y = 0; y < PlanetHeight - minCaveDepth; y++)
            {
                // Ne génère des caves que dans la partie solide
                if (GetTile(x, y) != TileType.Air)
                {
                    float caveValue = caveNoise.GetNoise(x, y);
                    
                    // Crée un trou si le noise dépasse le seuil
                    if (caveValue > caveThreshold)
                    {
                        SetTile(x, y, TileType.Air);
                    }
                }
            }
            
            if (x % 32 == 0)
            {
                await UniTask.Delay(stepDelay / 2, cancellationToken: cancellationToken);
            }
        }
    }
    
    private TileType DetermineTileType(int y, int surfaceY)
    {
        int depthFromSurface = surfaceY - y;
        
        // Surface (herbe/sable selon le biome)
        if (depthFromSurface <= surfaceLayerDepth)
        {
            return TileType.Grass;
        }
        
        // Couche de terre
        if (depthFromSurface < surfaceLayerDepth + dirtLayerDepth)
        {
            return TileType.Dirt;
        }
        
        // Pierre profonde
        return TileType.Stone;
    }
}