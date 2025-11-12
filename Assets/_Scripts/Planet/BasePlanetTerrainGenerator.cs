using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;

public abstract class BasePlanetTerrainGenerator : PlanetGenerationMethod
{
    [Header("Terrain Settings")]
    [SerializeField] protected float terrainScale = 50f;
    [SerializeField] protected int octaves = 4;
    [SerializeField] protected float persistence = 0.5f;
    [SerializeField] protected float lacunarity = 2f;
    [SerializeField] protected float groundHeightRatio = 0.4f; 

    [Header("Caves Settings")]
    [SerializeField] protected float caveFrequency = 0.05f;
    [SerializeField] protected float caveThreshold = 0.5f;

    protected abstract TileType GetSurfaceTile();
    protected abstract TileType GetGroundTile();
    protected abstract TileType GetStoneTile();
    protected abstract TileType GetOreTile();

    protected override async UniTask ApplyGeneration(CancellationToken cancellationToken)
    {
        Debug.Log($"{GetType().Name}: Génération procédurale Terraria-like...");

        FastNoiseLite heightNoise = new FastNoiseLite(seed);
        heightNoise.SetNoiseType(FastNoiseLite.NoiseType.OpenSimplex2);
        heightNoise.SetFrequency(1f / terrainScale);
        heightNoise.SetFractalType(FastNoiseLite.FractalType.FBm);
        heightNoise.SetFractalOctaves(octaves);

        FastNoiseLite caveNoise = new FastNoiseLite(seed + 999);
        caveNoise.SetNoiseType(FastNoiseLite.NoiseType.OpenSimplex2);
        caveNoise.SetFrequency(caveFrequency);

        int surfaceLevel = Mathf.FloorToInt(PlanetHeight * groundHeightRatio);

        for (int x = 0; x < PlanetWidth; x++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            float heightValue = heightNoise.GetNoise(x, 0);
            int terrainHeight = surfaceLevel + Mathf.FloorToInt(heightValue * 15f);

            for (int y = 0; y < PlanetHeight; y++)
            {
                if (y > terrainHeight)
                {
                    SetTile(x, y, TileType.Air);
                    continue;
                }

                float caveValue = Mathf.Abs(caveNoise.GetNoise(x, y));

                if (caveValue > caveThreshold)
                {
                    SetTile(x, y, TileType.Air);
                    continue;
                }

                if (y == terrainHeight)
                    SetTile(x, y, GetSurfaceTile());
                else if (y > terrainHeight - 5)
                    SetTile(x, y, GetGroundTile());
                else if (random.NextDouble() < 0.01f)
                    SetTile(x, y, GetOreTile());
                else
                    SetTile(x, y, GetStoneTile());
            }

            if (x % 16 == 0)
                await UniTask.Delay(stepDelay, cancellationToken: cancellationToken);
        }
    }
}
