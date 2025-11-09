using UnityEngine;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;

public abstract class PlanetGenerationMethod : ScriptableObject
{
    [Header("Generation Settings")]
    [SerializeField] protected int maxSteps = 20;
    [SerializeField] protected int stepDelay = 50; // milliseconds

    // Injected at runtime
    [NonSerialized] protected PlanetGenerator planetGenerator;
    [NonSerialized] protected int seed;
    [NonSerialized] protected System.Random random;
    [NonSerialized] private CancellationTokenSource cancellationTokenSource;

    protected PlanetGrid Grid => planetGenerator.Grid;
    protected int PlanetWidth => Grid.Width;
    protected int PlanetHeight => Grid.Height;

    public void Initialize(PlanetGenerator generator, int planetSeed)
    {
        planetGenerator = generator;
        seed = planetSeed;
        random = new System.Random(seed);

        Debug.Log($"{GetType().Name} initialized with seed: {seed}");
    }

    public async UniTask Generate()
    {
        // Cancel any ongoing generation
        cancellationTokenSource?.Cancel();
        await UniTask.Delay(stepDelay + 100);
        cancellationTokenSource?.Dispose();

        // Create new cancellation token
        cancellationTokenSource = new CancellationTokenSource();

        try
        {
            await UniTask.SwitchToMainThread();
            await ApplyGeneration(cancellationTokenSource.Token);
        }
        catch (OperationCanceledException)
        {
            Debug.Log($"{GetType().Name} generation was cancelled.");
        }
        finally
        {
            cancellationTokenSource?.Dispose();
            cancellationTokenSource = null;
        }
    }

    protected abstract UniTask ApplyGeneration(CancellationToken cancellationToken);

    #region Helper Methods
    protected void SetTile(int x, int y, TileType tileType)
    {
        if (planetGenerator.IsValidCoordinate(x, y))
        {
            planetGenerator.AddTileToGrid(x, y, tileType);
        }
    }

    protected TileType GetTile(int x, int y)
    {
        return planetGenerator.GetTileAt(x, y);
    }

    protected bool IsSolid(int x, int y)
    {
        TileType tile = GetTile(x, y);
        return tile != TileType.Air && tile != TileType.Water;
    }

    protected int CountNeighbors(int x, int y, TileType targetType, int range = 1)
    {
        int count = 0;

        for (int dx = -range; dx <= range; dx++)
        {
            for (int dy = -range; dy <= range; dy++)
            {
                if (dx == 0 && dy == 0)
                    continue;

                if (GetTile(x + dx, y + dy) == targetType)
                {
                    count++;
                }
            }
        }

        return count;
    }

    protected float GetNoiseValue(int x, int y, FastNoiseLite noise)
    {
        return noise.GetNoise(x, y);
    }
    #endregion
}