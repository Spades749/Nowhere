using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;

[CreateAssetMenu(fileName = "UnifiedTerrainGenerator", menuName = "Nowhere/Planet Generation/Unified Terrain")]
public class UnifiedTerrainGenerator : PlanetGenerationMethod
{
    [Header("Terrain Generation")]
    [SerializeField] private float terrainScale = 120f;
    [SerializeField] private int terrainAmplitude = 20;
    [SerializeField, Range(0f, 1f)] private float groundHeightRatio = 0.5f;
    
    [Header("Terrain Smoothing (Platformer-Friendly)")]
    [SerializeField] private bool smoothTerrain = true;
    [SerializeField, Range(1, 2)] private int maxHeightDifference = 1;
    [SerializeField] private bool useStaircaseMode = true;
    [SerializeField, Range(3, 10)] private int minStepWidth = 4;
    [SerializeField, Range(0f, 1f)] private float flatZoneProbability = 0.4f;
    [SerializeField] private int minFlatZoneLength = 8;
    [SerializeField] private int maxFlatZoneLength = 20;
    
    [Header("Detail Noise (micro-variations)")]
    [SerializeField] private bool useDetailNoise = false;
    [SerializeField] private float detailScale = 15f;
    [SerializeField] private int detailAmplitude = 3;
    
    [Header("Terrain Layers")]
    [SerializeField] private int surfaceLayerDepth = 3;
    [SerializeField] private int dirtLayerDepth = 20;
    
    [Header("Caves")]
    [SerializeField] private bool generateCaves = false;
    [SerializeField] private float caveFrequency = 0.04f;
    [SerializeField] private float caveThreshold = 0.6f;
    [SerializeField] private int minCaveDepth = 40;
    [SerializeField] private int caveSmoothingPasses = 2;
    
    [Header("Noise Settings")]
    [SerializeField] private int octaves = 3;
    [SerializeField] private float persistence = 0.4f;
    [SerializeField] private float lacunarity = 2f;
    
    private bool[,] caveMap;
    private int[] heightMap;
    
    protected override async UniTask ApplyGeneration(CancellationToken cancellationToken)
    {
        Debug.Log("=== Generating Platformer-Friendly Terrain ===");
        
        // === SETUP NOISES ===
        
        FastNoiseLite heightNoise = new FastNoiseLite(seed);
        heightNoise.SetNoiseType(FastNoiseLite.NoiseType.OpenSimplex2);
        heightNoise.SetFrequency(1f / terrainScale);
        heightNoise.SetFractalType(FastNoiseLite.FractalType.FBm);
        heightNoise.SetFractalOctaves(octaves);
        heightNoise.SetFractalLacunarity(lacunarity);
        heightNoise.SetFractalGain(persistence);
        
        FastNoiseLite detailNoise = null;
        if (useDetailNoise)
        {
            detailNoise = new FastNoiseLite(seed + 500);
            detailNoise.SetNoiseType(FastNoiseLite.NoiseType.OpenSimplex2);
            detailNoise.SetFrequency(1f / detailScale);
        }
        
        FastNoiseLite caveNoise = null;
        if (generateCaves)
        {
            caveNoise = new FastNoiseLite(seed + 999);
            caveNoise.SetNoiseType(FastNoiseLite.NoiseType.Cellular);
            caveNoise.SetCellularDistanceFunction(FastNoiseLite.CellularDistanceFunction.Euclidean);
            caveNoise.SetCellularReturnType(FastNoiseLite.CellularReturnType.Distance);
            caveNoise.SetFrequency(caveFrequency);
            
            caveMap = new bool[PlanetWidth, PlanetHeight];
        }
        
        int baseGroundLevel = Mathf.FloorToInt(PlanetHeight * groundHeightRatio);
        
        // === PHASE 1 : GENERATION DE LA HEIGHT MAP ===
        Debug.Log("Phase 1: Generating height map...");
        
        heightMap = new int[PlanetWidth];
        
        for (int x = 0; x < PlanetWidth; x++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            
            float heightValue = heightNoise.GetNoise(x, 0);
            
            if (useDetailNoise && detailNoise != null)
            {
                float detailValue = detailNoise.GetNoise(x, 0);
                heightValue += detailValue * 0.2f;
            }
            
            int terrainHeight = baseGroundLevel + Mathf.RoundToInt(heightValue * terrainAmplitude);
            terrainHeight = Mathf.Clamp(terrainHeight, 10, PlanetHeight - 10);
            
            heightMap[x] = terrainHeight;
        }
        
        // === PHASE 2 : LISSAGE DU TERRAIN ===
        if (smoothTerrain)
        {
            Debug.Log("Phase 2: Smoothing terrain...");
            heightMap = SmoothHeightMap(heightMap);
            await UniTask.Delay(10, cancellationToken: cancellationToken);
        }
        
        // === PHASE 3 : MODE ESCALIER (si activé) ===
        if (useStaircaseMode)
        {
            Debug.Log("Phase 3: Creating staircase terrain...");
            heightMap = MakeStaircase(heightMap);
            await UniTask.Delay(10, cancellationToken: cancellationToken);
        }
        
        // === PHASE 4 : GENERATION DES ZONES PLATES ===
        Debug.Log("Phase 4: Adding flat zones...");
        heightMap = AddFlatZones(heightMap);
        await UniTask.Delay(10, cancellationToken: cancellationToken);
        
        // === PHASE 5 : PLACEMENT DES TILES ===
        Debug.Log("Phase 5: Placing tiles...");
        
        for (int x = 0; x < PlanetWidth; x++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            
            int terrainHeight = heightMap[x];
            
            for (int y = 0; y < PlanetHeight; y++)
            {
                if (y > terrainHeight)
                {
                    SetTile(x, y, TileType.Air);
                }
                else
                {
                    TileType tileType = DetermineTileType(y, terrainHeight);
                    SetTile(x, y, tileType);
                }
            }
            
            if (x % 32 == 0)
            {
                await UniTask.Delay(stepDelay, cancellationToken: cancellationToken);
            }
        }
        
        // === PHASE 6 : CAVES (optionnel) ===
        if (generateCaves && caveNoise != null)
        {
            Debug.Log("Phase 6: Generating caves...");
            await GenerateCaves(caveNoise, cancellationToken);
        }
        
        Debug.Log("=== Terrain Generation Complete! ===");
    }
    
    private int[] SmoothHeightMap(int[] heights)
    {
        int[] smoothed = new int[heights.Length];
        
        // Première passe : lissage strict gauche vers droite
        for (int x = 0; x < heights.Length; x++)
        {
            if (x == 0)
            {
                smoothed[x] = heights[x];
                continue;
            }
            
            int currentHeight = heights[x];
            int previousHeight = smoothed[x - 1];
            int heightDiff = currentHeight - previousHeight;
            
            // Force une différence maximale stricte
            if (heightDiff > maxHeightDifference)
            {
                smoothed[x] = previousHeight + maxHeightDifference;
            }
            else if (heightDiff < -maxHeightDifference)
            {
                smoothed[x] = previousHeight - maxHeightDifference;
            }
            else
            {
                smoothed[x] = currentHeight;
            }
        }
        
        // Deuxième passe : lissage droite vers gauche
        for (int x = heights.Length - 2; x >= 0; x--)
        {
            int currentHeight = smoothed[x];
            int nextHeight = smoothed[x + 1];
            int heightDiff = currentHeight - nextHeight;
            
            if (heightDiff > maxHeightDifference)
            {
                smoothed[x] = nextHeight + maxHeightDifference;
            }
            else if (heightDiff < -maxHeightDifference)
            {
                smoothed[x] = nextHeight - maxHeightDifference;
            }
        }
        
        // Troisième passe : moyenne mobile
        int[] final = new int[heights.Length];
        for (int x = 0; x < heights.Length; x++)
        {
            if (x == 0 || x == heights.Length - 1)
            {
                final[x] = smoothed[x];
            }
            else
            {
                int sum = smoothed[x - 1] + smoothed[x] + smoothed[x + 1];
                final[x] = Mathf.RoundToInt(sum / 3f);
            }
        }
        
        return final;
    }
    
    private int[] MakeStaircase(int[] heights)
    {
        int[] stairs = new int[heights.Length];
        stairs[0] = heights[0];
        
        int currentStepWidth = 0;
        int targetHeight = heights[0];
        
        for (int x = 1; x < heights.Length; x++)
        {
            int desiredHeight = heights[x];
            int currentHeight = stairs[x - 1];
            
            // Calcule la différence avec la hauteur souhaitée
            int diff = desiredHeight - currentHeight;
            
            // Si on est sur un palier assez large, on peut changer de hauteur
            if (currentStepWidth >= minStepWidth || Mathf.Abs(diff) > 3)
            {
                // Décide si on monte, descend ou reste plat
                if (diff > 0)
                {
                    // Monte d'un seul bloc
                    stairs[x] = currentHeight + 1;
                    currentStepWidth = 0;
                    targetHeight = stairs[x];
                }
                else if (diff < -1)
                {
                    // Descend d'un seul bloc
                    stairs[x] = currentHeight - 1;
                    currentStepWidth = 0;
                    targetHeight = stairs[x];
                }
                else
                {
                    // Reste au même niveau
                    stairs[x] = currentHeight;
                    currentStepWidth++;
                }
            }
            else
            {
                // Continue le palier actuel
                stairs[x] = currentHeight;
                currentStepWidth++;
            }
        }
        
        return stairs;
    }
    
    private int[] AddFlatZones(int[] heights)
    {
        int[] result = new int[heights.Length];
        System.Array.Copy(heights, result, heights.Length);
        
        System.Random rand = new System.Random(seed + 2000);
        
        int x = 0;
        while (x < heights.Length)
        {
            // Chance de créer une zone plate
            if (rand.NextDouble() < flatZoneProbability)
            {
                int flatLength = rand.Next(minFlatZoneLength, maxFlatZoneLength + 1);
                int flatHeight = result[x];
                
                // Applique la hauteur plate
                for (int i = 0; i < flatLength && (x + i) < heights.Length; i++)
                {
                    result[x + i] = flatHeight;
                }
                
                x += flatLength;
            }
            else
            {
                x++;
            }
        }
        
        return result;
    }
    
    private async UniTask GenerateCaves(FastNoiseLite caveNoise, CancellationToken cancellationToken)
    {
        Debug.Log("  - Generating cave noise map...");
        
        for (int x = 0; x < PlanetWidth; x++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            
            for (int y = minCaveDepth; y < PlanetHeight - minCaveDepth; y++)
            {
                TileType tile = GetTile(x, y);
                
                if (tile != TileType.Air)
                {
                    float caveValue = caveNoise.GetNoise(x, y);
                    caveValue = (caveValue + 1f) * 0.5f;
                    caveMap[x, y] = caveValue > caveThreshold;
                }
            }
            
            if (x % 64 == 0)
            {
                await UniTask.Delay(stepDelay / 2, cancellationToken: cancellationToken);
            }
        }
        
        Debug.Log($"  - Smoothing caves ({caveSmoothingPasses} passes)...");
        
        for (int pass = 0; pass < caveSmoothingPasses; pass++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            caveMap = SmoothCaveMap(caveMap);
            await UniTask.Delay(50, cancellationToken: cancellationToken);
        }
        
        Debug.Log("  - Applying caves to terrain...");
        
        for (int x = 0; x < PlanetWidth; x++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            
            for (int y = minCaveDepth; y < PlanetHeight - minCaveDepth; y++)
            {
                if (caveMap[x, y])
                {
                    SetTile(x, y, TileType.Air);
                }
            }
            
            if (x % 64 == 0)
            {
                await UniTask.Delay(stepDelay / 2, cancellationToken: cancellationToken);
            }
        }
        
        Debug.Log("  - Caves generated!");
    }
    
    private bool[,] SmoothCaveMap(bool[,] oldMap)
    {
        bool[,] newMap = new bool[PlanetWidth, PlanetHeight];
        
        for (int x = 1; x < PlanetWidth - 1; x++)
        {
            for (int y = 1; y < PlanetHeight - 1; y++)
            {
                int neighborCaves = CountNeighborCaves(oldMap, x, y);
                newMap[x, y] = neighborCaves >= 5;
            }
        }
        
        return newMap;
    }
    
    private int CountNeighborCaves(bool[,] map, int x, int y)
    {
        int count = 0;
        
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                if (dx == 0 && dy == 0) continue;
                
                int nx = x + dx;
                int ny = y + dy;
                
                if (nx >= 0 && nx < PlanetWidth && ny >= 0 && ny < PlanetHeight)
                {
                    if (map[nx, ny]) count++;
                }
                else
                {
                    count++;
                }
            }
        }
        
        return count;
    }
    
    private TileType DetermineTileType(int y, int surfaceY)
    {
        int depthFromSurface = surfaceY - y;
        
        if (depthFromSurface <= surfaceLayerDepth)
        {
            return TileType.Grass;
        }
        
        if (depthFromSurface < surfaceLayerDepth + dirtLayerDepth)
        {
            return TileType.Dirt;
        }
        
        return TileType.Stone;
    }
}