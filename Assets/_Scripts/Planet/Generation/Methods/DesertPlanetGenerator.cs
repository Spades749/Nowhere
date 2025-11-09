using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;

[CreateAssetMenu(menuName = "Nowhere/Planet Generation/Desert Planet")]
public class DesertPlanetGenerator : PlanetGenerationMethod
{
    [Header("Desert Settings")]
    [SerializeField] private float duneFrequency = 0.03f;
    [SerializeField] private float duneAmplitude = 0.2f;
    [SerializeField] private float baseHeight = 0.3f; // 30% de hauteur de base

    [Header("Oasis Settings")]
    [SerializeField] private float oasisChance = 0.01f;
    [SerializeField] private int oasisRadius = 8;

    protected override async UniTask ApplyGeneration(CancellationToken cancellationToken)
    {
        Debug.Log("Generating Desert Planet...");

        // Setup noise for dunes
        FastNoiseLite duneNoise = new FastNoiseLite(seed);
        duneNoise.SetNoiseType(FastNoiseLite.NoiseType.OpenSimplex2);
        duneNoise.SetFrequency(duneFrequency);
        duneNoise.SetFractalType(FastNoiseLite.FractalType.Ridged);
        duneNoise.SetFractalOctaves(3);

        // Generate sandy terrain
        await GenerateDunes(duneNoise, cancellationToken);

        // Add occasional oasis
        await GenerateOasis(cancellationToken);

        // Add rocks
        await GenerateRocks(cancellationToken);

        Debug.Log("Desert Planet generated!");
    }

    private async UniTask GenerateDunes(FastNoiseLite noise, CancellationToken cancellationToken)
    {
        int baseHeightY = Mathf.FloorToInt(PlanetHeight * baseHeight);

        for (int x = 0; x < PlanetWidth; x++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            float noiseValue = (GetNoiseValue(x, 0, noise) + 1f) * 0.5f; // Normalize to 0-1
            int terrainHeight = baseHeightY + Mathf.FloorToInt(noiseValue * PlanetHeight * duneAmplitude);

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

        if (depth < 5)
            return TileType.Sand;
        else if (depth < 15)
            return TileType.Stone;
        else
            return TileType.Stone;
    }

    private async UniTask GenerateOasis(CancellationToken cancellationToken)
    {
        int oasisCount = Mathf.FloorToInt(PlanetWidth / 200f);

        for (int i = 0; i < oasisCount; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            int oasisX = random.Next(oasisRadius, PlanetWidth - oasisRadius);

            // Find surface at oasis position
            int surfaceY = FindSurfaceY(oasisX);

            if (surfaceY > 0)
            {
                // Create water pool
                for (int dx = -oasisRadius; dx <= oasisRadius; dx++)
                {
                    for (int dy = -oasisRadius / 2; dy <= 0; dy++)
                    {
                        int x = oasisX + dx;
                        int y = surfaceY + dy;

                        float distance = Mathf.Sqrt(dx * dx + dy * dy * 4);

                        if (distance < oasisRadius)
                        {
                            if (dy == 0 && distance < oasisRadius - 1)
                            {
                                SetTile(x, y, TileType.Water);
                            }
                            else if (dy < 0)
                            {
                                SetTile(x, y, TileType.Dirt);
                            }
                        }
                    }
                }

                // Add vegetation around oasis
                for (int dx = -oasisRadius - 2; dx <= oasisRadius + 2; dx++)
                {
                    int x = oasisX + dx;
                    int y = FindSurfaceY(x) + 1;

                    if (random.NextDouble() < 0.3f)
                    {
                        SetTile(x, y, TileType.Tree);
                    }
                }
            }

            await UniTask.Delay(stepDelay * 2, cancellationToken: cancellationToken);
        }
    }

    private async UniTask GenerateRocks(CancellationToken cancellationToken)
    {
        FastNoiseLite rockNoise = new FastNoiseLite(seed + 1000);
        rockNoise.SetFrequency(0.1f);

        for (int x = 0; x < PlanetWidth; x += 3)
        {
            cancellationToken.ThrowIfCancellationRequested();

            float noiseValue = GetNoiseValue(x, 0, rockNoise);

            if (noiseValue > 0.6f)
            {
                int surfaceY = FindSurfaceY(x);

                if (surfaceY > 0 && GetTile(x, surfaceY) == TileType.Sand)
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
            if (GetTile(x, y) != TileType.Air)
            {
                return y;
            }
        }
        return 0;
    }
}