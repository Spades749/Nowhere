using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;

[CreateAssetMenu(menuName = "Nowhere/Planet Generation/Rocky Planet")]
public class RockyPlanetGenerator : PlanetGenerationMethod
{
    [Header("Rocky Settings")]
    [SerializeField] private float mountainFrequency = 0.015f;
    [SerializeField] private float mountainAmplitude = 0.5f;
    [SerializeField] private float baseHeight = 0.2f;

    [Header("Cave Settings")]
    [SerializeField] private float caveFrequency = 0.05f;
    [SerializeField] private float caveThreshold = 0.55f;
    [SerializeField] private int caveStartDepth = 20;

    [Header("Ore Distribution")]
    [SerializeField] private float oreFrequency = 0.1f;
    [SerializeField] private float ironOreChance = 0.3f;
    [SerializeField] private float goldOreChance = 0.1f;
    [SerializeField] private float coalChance = 0.2f;

    protected override async UniTask ApplyGeneration(CancellationToken cancellationToken)
    {
        Debug.Log("Generating Rocky Planet...");

        // Setup noise generators
        FastNoiseLite terrainNoise = new FastNoiseLite(seed);
        terrainNoise.SetNoiseType(FastNoiseLite.NoiseType.OpenSimplex2);
        terrainNoise.SetFrequency(mountainFrequency);
        terrainNoise.SetFractalType(FastNoiseLite.FractalType.Ridged);
        terrainNoise.SetFractalOctaves(5);

        FastNoiseLite caveNoise = new FastNoiseLite(seed + 1000);
        caveNoise.SetNoiseType(FastNoiseLite.NoiseType.Perlin);
        caveNoise.SetFrequency(caveFrequency);

        // Generate mountains
        await GenerateMountains(terrainNoise, cancellationToken);

        // Carve caves
        await GenerateCaves(caveNoise, cancellationToken);

        // Place ores
        await GenerateOres(cancellationToken);

        // Add surface details
        await GenerateSurfaceDetails(cancellationToken);

        Debug.Log("Rocky Planet generated!");
    }

    private async UniTask GenerateMountains(FastNoiseLite noise, CancellationToken cancellationToken)
    {
        int baseHeightY = Mathf.FloorToInt(PlanetHeight * baseHeight);

        for (int x = 0; x < PlanetWidth; x++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            float noiseValue = (GetNoiseValue(x, 0, noise) + 1f) * 0.5f;
            int terrainHeight = baseHeightY + Mathf.FloorToInt(noiseValue * PlanetHeight * mountainAmplitude);

            for (int y = 0; y < terrainHeight; y++)
            {
                TileType tileType = DetermineTileType(y, terrainHeight);
                SetTile(x, y, tileType);
            }

            if (x % 16 == 0)
            {
                await UniTask.Delay(stepDelay, cancellationToken: cancellationToken);
            }
        }
    }

    private TileType DetermineTileType(int y, int surfaceY)
    {
        int depth = surfaceY - y;

        if (depth < 3)
            return TileType.Stone;
        else if (depth < 10)
            return TileType.Stone;
        else
            return TileType.Stone;
    }

    private async UniTask GenerateCaves(FastNoiseLite caveNoise, CancellationToken cancellationToken)
    {
        for (int x = 0; x < PlanetWidth; x++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            for (int y = 0; y < PlanetHeight; y++)
            {
                // Only carve caves below surface
                int surfaceY = FindSurfaceY(x);
                if (y > surfaceY - caveStartDepth)
                    continue;

                // Check if current position should be a cave
                float caveValue = (GetNoiseValue(x, y, caveNoise) + 1f) * 0.5f;

                if (caveValue > caveThreshold && GetTile(x, y) == TileType.Stone)
                {
                    SetTile(x, y, TileType.Air);
                }
            }

            if (x % 32 == 0)
            {
                await UniTask.Delay(stepDelay, cancellationToken: cancellationToken);
            }
        }
    }

    private async UniTask GenerateOres(CancellationToken cancellationToken)
    {
        FastNoiseLite oreNoise = new FastNoiseLite(seed + 2000);
        oreNoise.SetFrequency(oreFrequency);

        for (int x = 0; x < PlanetWidth; x++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            for (int y = 0; y < PlanetHeight; y++)
            {
                if (GetTile(x, y) != TileType.Stone)
                    continue;

                float oreValue = (GetNoiseValue(x, y, oreNoise) + 1f) * 0.5f;

                // Iron ore (common, shallow)
                if (y > PlanetHeight * 0.3f && oreValue > 0.7f && random.NextDouble() < ironOreChance)
                {
                    SetTile(x, y, TileType.IronOre);
                }
                // Gold ore (rare, deep)
                else if (y < PlanetHeight * 0.4f && oreValue > 0.85f && random.NextDouble() < goldOreChance)
                {
                    SetTile(x, y, TileType.GoldOre);
                }
                // Coal (medium, mid-level)
                else if (y > PlanetHeight * 0.2f && y < PlanetHeight * 0.6f && oreValue > 0.75f && random.NextDouble() < coalChance)
                {
                    SetTile(x, y, TileType.Coal);
                }
            }

            if (x % 64 == 0)
            {
                await UniTask.Delay(stepDelay / 2, cancellationToken: cancellationToken);
            }
        }
    }

    private async UniTask GenerateSurfaceDetails(CancellationToken cancellationToken)
    {
        for (int x = 0; x < PlanetWidth; x += 2)
        {
            cancellationToken.ThrowIfCancellationRequested();

            int surfaceY = FindSurfaceY(x);

            if (surfaceY > 0 && GetTile(x, surfaceY) == TileType.Stone)
            {
                // Occasionally place boulders on surface
                if (random.NextDouble() < 0.05f)
                {
                    SetTile(x, surfaceY + 1, TileType.Stone);
                }
            }
        }

        await UniTask.Yield();
    }

    private int FindSurfaceY(int x)
    {
        for (int y = PlanetHeight - 1; y >= 0; y--)
        {
            if (IsSolid(x, y))
            {
                return y;
            }
        }
        return 0;
    }
}