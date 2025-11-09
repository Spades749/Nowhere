using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;

[CreateAssetMenu(menuName = "Nowhere/Planet Generation/Forest Planet")]
public class ForestPlanetGenerator : PlanetGenerationMethod
{
    [Header("Forest Settings")]
    [SerializeField] private float terrainFrequency = 0.025f;
    [SerializeField] private float terrainAmplitude = 0.15f;
    [SerializeField] private float baseHeight = 0.4f;

    [Header("Vegetation Settings")]
    [SerializeField] private float treeFrequency = 0.4f;
    [SerializeField] private float bushFrequency = 0.6f;
    [SerializeField] private float flowerFrequency = 0.3f;
    [SerializeField] private int minTreeSpacing = 3;

    [Header("Water Settings")]
    [SerializeField] private float lakeChance = 0.02f;
    [SerializeField] private int lakeRadius = 6;

    protected override async UniTask ApplyGeneration(CancellationToken cancellationToken)
    {
        Debug.Log("Generating Forest Planet...");

        // Setup noise
        FastNoiseLite terrainNoise = new FastNoiseLite(seed);
        terrainNoise.SetNoiseType(FastNoiseLite.NoiseType.OpenSimplex2);
        terrainNoise.SetFrequency(terrainFrequency);
        terrainNoise.SetFractalType(FastNoiseLite.FractalType.FBm);
        terrainNoise.SetFractalOctaves(4);

        // Generate rolling hills
        await GenerateHills(terrainNoise, cancellationToken);

        // Add lakes
        await GenerateLakes(cancellationToken);

        // Plant trees
        await GenerateTrees(cancellationToken);

        // Add bushes and flowers
        await GenerateGroundVegetation(cancellationToken);

        Debug.Log("Forest Planet generated!");
    }

    private async UniTask GenerateHills(FastNoiseLite noise, CancellationToken cancellationToken)
    {
        int baseHeightY = Mathf.FloorToInt(PlanetHeight * baseHeight);

        for (int x = 0; x < PlanetWidth; x++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            float noiseValue = GetNoiseValue(x, 0, noise);
            int terrainHeight = baseHeightY + Mathf.FloorToInt(noiseValue * PlanetHeight * terrainAmplitude);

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

        if (depth == 0)
            return TileType.Grass;
        else if (depth < 5)
            return TileType.Dirt;
        else
            return TileType.Stone;
    }

    private async UniTask GenerateLakes(CancellationToken cancellationToken)
    {
        int lakeCount = Mathf.FloorToInt(PlanetWidth / 150f);

        for (int i = 0; i < lakeCount; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            int lakeX = random.Next(lakeRadius, PlanetWidth - lakeRadius);
            int surfaceY = FindSurfaceY(lakeX);

            if (surfaceY > 0)
            {
                // Create lake depression
                for (int dx = -lakeRadius; dx <= lakeRadius; dx++)
                {
                    for (int dy = -lakeRadius / 2; dy <= 1; dy++)
                    {
                        int x = lakeX + dx;
                        int y = surfaceY + dy;

                        float distance = Mathf.Sqrt(dx * dx + dy * dy * 4);

                        if (distance < lakeRadius)
                        {
                            if (dy <= 0)
                            {
                                SetTile(x, y, TileType.Dirt);
                            }
                            else
                            {
                                SetTile(x, y, TileType.Water);
                            }
                        }
                    }
                }
            }

            await UniTask.Delay(stepDelay * 2, cancellationToken: cancellationToken);
        }
    }

    private async UniTask GenerateTrees(CancellationToken cancellationToken)
    {
        int lastTreeX = -minTreeSpacing;

        for (int x = 0; x < PlanetWidth; x++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            // Respect tree spacing
            if (x - lastTreeX < minTreeSpacing)
                continue;

            int surfaceY = FindSurfaceY(x);

            if (surfaceY > 0 && GetTile(x, surfaceY) == TileType.Grass)
            {
                if (random.NextDouble() < treeFrequency)
                {
                    // Check if there's space above
                    bool canPlaceTree = true;
                    for (int dy = 1; dy <= 5; dy++)
                    {
                        if (GetTile(x, surfaceY + dy) != TileType.Air)
                        {
                            canPlaceTree = false;
                            break;
                        }
                    }

                    if (canPlaceTree)
                    {
                        PlaceTree(x, surfaceY + 1);
                        lastTreeX = x;
                    }
                }
            }

            if (x % 32 == 0)
            {
                await UniTask.Delay(stepDelay / 2, cancellationToken: cancellationToken);
            }
        }
    }

    private void PlaceTree(int x, int baseY)
    {
        int treeHeight = random.Next(3, 6);

        // Trunk
        for (int dy = 0; dy < treeHeight; dy++)
        {
            SetTile(x, baseY + dy, TileType.Tree);
        }

        // Simple canopy
        int canopyY = baseY + treeHeight;
        SetTile(x - 1, canopyY, TileType.Tree);
        SetTile(x, canopyY, TileType.Tree);
        SetTile(x + 1, canopyY, TileType.Tree);
        SetTile(x, canopyY + 1, TileType.Tree);
    }

    private async UniTask GenerateGroundVegetation(CancellationToken cancellationToken)
    {
        for (int x = 0; x < PlanetWidth; x += 2)
        {
            cancellationToken.ThrowIfCancellationRequested();

            int surfaceY = FindSurfaceY(x);

            if (surfaceY > 0 && GetTile(x, surfaceY) == TileType.Grass && GetTile(x, surfaceY + 1) == TileType.Air)
            {
                double roll = random.NextDouble();

                if (roll < bushFrequency * 0.3f)
                {
                    SetTile(x, surfaceY + 1, TileType.Bush);
                }
                else if (roll < (bushFrequency * 0.3f) + (flowerFrequency * 0.2f))
                {
                    SetTile(x, surfaceY + 1, TileType.Flower);
                }
            }
        }

        await UniTask.Yield();
    }

    private int FindSurfaceY(int x)
    {
        for (int y = PlanetHeight - 1; y >= 0; y--)
        {
            TileType tile = GetTile(x, y);
            if (tile == TileType.Grass || tile == TileType.Dirt || tile == TileType.Stone)
            {
                return y;
            }
        }
        return 0;
    }
}