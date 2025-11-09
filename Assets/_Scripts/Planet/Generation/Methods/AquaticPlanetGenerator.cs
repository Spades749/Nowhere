using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;

[CreateAssetMenu(menuName = "Nowhere/Planet Generation/Aquatic Planet")]
public class AquaticPlanetGenerator : PlanetGenerationMethod
{
    [Header("Aquatic Settings")]
    [SerializeField] private float waterLevel = 0.6f; // 60% de la hauteur = eau
    [SerializeField] private float islandFrequency = 0.02f;
    [SerializeField] private float terrainAmplitude = 0.3f;

    [Header("Terrain Distribution")]
    [SerializeField, Range(0, 1)] private float sandThreshold = 0.1f;
    [SerializeField, Range(0, 1)] private float dirtThreshold = 0.3f;
    [SerializeField, Range(0, 1)] private float stoneThreshold = 0.6f;

    protected override async UniTask ApplyGeneration(CancellationToken cancellationToken)
    {
        Debug.Log("Generating Aquatic Planet...");

        // Setup noise
        FastNoiseLite terrainNoise = new FastNoiseLite(seed);
        terrainNoise.SetNoiseType(FastNoiseLite.NoiseType.OpenSimplex2);
        terrainNoise.SetFrequency(islandFrequency);
        terrainNoise.SetFractalType(FastNoiseLite.FractalType.FBm);
        terrainNoise.SetFractalOctaves(4);

        // Generate base terrain
        await GenerateBaseTerrain(terrainNoise, cancellationToken);

        // Add water
        await GenerateWater(cancellationToken);

        // Add vegetation on islands
        await GenerateVegetation(cancellationToken);

        Debug.Log("Aquatic Planet generated!");
    }

    private async UniTask GenerateBaseTerrain(FastNoiseLite noise, CancellationToken cancellationToken)
    {
        int waterLineY = Mathf.FloorToInt(PlanetHeight * waterLevel);

        for (int x = 0; x < PlanetWidth; x++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            float noiseValue = GetNoiseValue(x, 0, noise);
            int terrainHeight = waterLineY + Mathf.FloorToInt(noiseValue * PlanetHeight * terrainAmplitude);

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
        float depthRatio = (float)depth / surfaceY;

        if (depth < 2)
            return TileType.Sand;
        else if (depthRatio < dirtThreshold)
            return TileType.Dirt;
        else if (depthRatio < stoneThreshold)
            return TileType.Stone;
        else
            return TileType.Stone;
    }

    private async UniTask GenerateWater(CancellationToken cancellationToken)
    {
        int waterLineY = Mathf.FloorToInt(PlanetHeight * waterLevel);

        for (int x = 0; x < PlanetWidth; x++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            for (int y = 0; y < waterLineY; y++)
            {
                if (GetTile(x, y) == TileType.Air)
                {
                    SetTile(x, y, TileType.Water);
                }
            }

            if (x % 32 == 0)
            {
                await UniTask.Delay(stepDelay / 2, cancellationToken: cancellationToken);
            }
        }
    }

    private async UniTask GenerateVegetation(CancellationToken cancellationToken)
    {
        for (int x = 0; x < PlanetWidth; x += 5)
        {
            cancellationToken.ThrowIfCancellationRequested();

            // Find surface
            for (int y = PlanetHeight - 1; y >= 0; y--)
            {
                if (GetTile(x, y) == TileType.Sand && GetTile(x, y + 1) == TileType.Air)
                {
                    if (random.NextDouble() < 0.1f)
                    {
                        SetTile(x, y + 1, TileType.Bush);
                    }
                    break;
                }
            }
        }

        await UniTask.Yield();
    }
}