using UnityEngine;
using Cysharp.Threading.Tasks;
using System;

public class PlanetGenerator : MonoBehaviour
{
    public static PlanetGenerator Instance { get; private set; }

    #region Planet Data
    [Header("Current Planet")]
    private PlanetData currentPlanet;

    public PlanetData CurrentPlanet => currentPlanet;
    #endregion

    #region Generation Methods
    [Header("Generation Method")]
    [SerializeField] private UnifiedTerrainGenerator terrainGenerator;
    
    [Header("Decoration Generators")]
    [SerializeField] private DecorationGenerator aquaticDecorationGenerator;
    [SerializeField] private DecorationGenerator desertDecorationGenerator;
    [SerializeField] private DecorationGenerator forestDecorationGenerator;
    [SerializeField] private DecorationGenerator rockyDecorationGenerator;

    private DecorationGenerator currentDecorationGenerator;
    
    [Header("Parallax System")]
    [SerializeField] private SimpleParallaxSwitcher parallaxSwitcher;
    
    [Header("Tileset Configs")]
    [SerializeField] private PlanetTilesetConfig aquaticTileset;
    [SerializeField] private PlanetTilesetConfig desertTileset;
    [SerializeField] private PlanetTilesetConfig rockyTileset;
    [SerializeField] private PlanetTilesetConfig forestTileset;
    [SerializeField] private PlanetTilesetConfig lavaTileset;
    
    private PlanetTilesetConfig currentTileset;
    #endregion

    #region Grid System
    [Header("Grid Configuration")]
    [SerializeField] private int planetWidth = 512;
    [SerializeField] private int planetHeight = 5;
    [SerializeField] private float tileSize = 1f;

    private PlanetGrid planetGrid;
    public PlanetGrid Grid => planetGrid;
    #endregion

    #region Chunk System
    [Header("Chunk System")]
    [SerializeField] private int chunkSize = 32;
    [SerializeField] private PlanetChunkManager chunkManager;

    public int ChunkSize => chunkSize;
    #endregion

    #region Generation State
    private bool isGenerating = false;
    private bool isGenerated = false;

    public bool IsGenerating => isGenerating;
    public bool IsGenerated => isGenerated;
    #endregion

    #region Events
    public event Action<PlanetData> OnGenerationStarted;
    public event Action<PlanetData> OnGenerationCompleted;
    public event Action<float> OnGenerationProgress;
    #endregion

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        PlanetData testPlanet = new PlanetData
        {
            planetName = "TestWorld",
            //C ICI QUE TU LANCES LA BONNE MAP MATHIS 
            planetType = PlanetType.Forest,
            planetSeed = UnityEngine.Random.Range(0, int.MaxValue),
            size = PlanetSize.Medium
        };

        GeneratePlanet(testPlanet);
    }


    public void GeneratePlanet(PlanetData planetData)
    {
        if (planetData == null)
        {
            Debug.LogError("Cannot generate null planet!");
            return;
        }

        currentPlanet = planetData;

        int width = GetPlanetWidth(planetData.size);
        int height = GetPlanetHeight(planetData.size);

        planetWidth = width;
        planetHeight = height;

        Debug.Log($"Generating {planetData.planetType} planet: {planetData.planetName} ({width}x{height})");

        GeneratePlanetAsync().Forget();
    }

    private async UniTaskVoid GeneratePlanetAsync()
{
    if (isGenerating)
    {
        Debug.LogWarning("Already generating a planet!");
        return;
    }

    isGenerating = true;
    isGenerated = false;

    OnGenerationStarted?.Invoke(currentPlanet);
    
    var cts = new System.Threading.CancellationTokenSource();

    try
    {
        await InitializeGrid(planetWidth, planetHeight);
        OnGenerationProgress?.Invoke(0.2f);

        currentTileset = GetTilesetForType(currentPlanet.planetType);
        if (currentTileset != null)
        {
            currentTileset.GenerateTiles();
        }

        InitializeChunkManager();
        OnGenerationProgress?.Invoke(0.3f);

        await GenerateTerrain();
        OnGenerationProgress?.Invoke(0.6f);
        
        currentDecorationGenerator = GetDecorationGeneratorForType(currentPlanet.planetType);

        if (currentDecorationGenerator != null)
        {
            Debug.Log($"Generating decorations with {currentPlanet.planetType} generator...");
            await currentDecorationGenerator.Generate(this, currentPlanet.planetSeed, cts.Token);
        }
        else
        {
            Debug.LogWarning($"No decoration generator for {currentPlanet.planetType}!");
        }

        if (chunkManager != null)
        {
            Debug.Log("Refreshing chunks with autotiling...");
            chunkManager.RefreshAllChunks();
        }
        OnGenerationProgress?.Invoke(0.8f);
        
        if (MobSpawner.Instance != null)
        {
            Debug.Log("Spawning mobs...");
            await MobSpawner.Instance.SpawnMobsForPlanet(
                currentPlanet.planetType, 
                currentPlanet.planetSeed, 
                cts.Token
            );
        }
        else
        {
            Debug.LogWarning("MobSpawner instance not found!");
        }
        OnGenerationProgress?.Invoke(0.9f);

        await FinalizeGeneration();
        OnGenerationProgress?.Invoke(1.0f);

        isGenerated = true;
        OnGenerationCompleted?.Invoke(currentPlanet);

        Debug.Log($"Planet generation completed: {currentPlanet.planetName}");
    }
    catch (System.OperationCanceledException)
    {
        Debug.LogWarning("Planet generation was cancelled.");
    }
    catch (Exception e)
    {
        Debug.LogError($"Error during planet generation: {e.Message}\n{e.StackTrace}");
    }
    finally
    {
        isGenerating = false;
        cts?.Dispose();
    }
}

    private int GetPlanetWidth(PlanetSize size)
    {
        return size switch
        {
            PlanetSize.Small => 256,
            PlanetSize.Medium => 1000,
            PlanetSize.Large => 1024,
            _ => 512
        };
    }

    private int GetPlanetHeight(PlanetSize size)
    {
        return size switch
        {
            PlanetSize.Small => 5,
            PlanetSize.Medium => 150,
            PlanetSize.Large => 10,
            _ => 5
        };
    }

    private async UniTask InitializeGrid(int width, int height)
    {
        planetGrid = new PlanetGrid(width, height, tileSize);
        Debug.Log($"Grid initialized: {width}x{height}");
        await UniTask.Yield();
    }

    private void InitializeChunkManager()
    {
        if (chunkManager == null)
        {
            chunkManager = gameObject.AddComponent<PlanetChunkManager>();
        }

        chunkManager.Initialize(this, chunkSize, currentTileset);
        Debug.Log($"Chunk manager initialized with chunk size: {chunkSize}");
    }

    private async UniTask GenerateTerrain()
    {
        if (terrainGenerator == null)
        {
            Debug.LogError("Terrain generator not assigned!");
            return;
        }

        terrainGenerator.Initialize(this, currentPlanet.planetSeed);
        await terrainGenerator.Generate();
    }

    private PlanetTilesetConfig GetTilesetForType(PlanetType type)
    {
        return type switch
        {
            PlanetType.Aquatic => aquaticTileset,
            PlanetType.Desert => desertTileset,
            PlanetType.Rocky => rockyTileset,
            PlanetType.Forest => forestTileset,
            _ => forestTileset
        };
    }
    
    private DecorationGenerator GetDecorationGeneratorForType(PlanetType type)
    {
        return type switch
        {
            PlanetType.Aquatic => aquaticDecorationGenerator,
            PlanetType.Desert => desertDecorationGenerator,
            PlanetType.Rocky => rockyDecorationGenerator,
            PlanetType.Forest => forestDecorationGenerator,
            _ => forestDecorationGenerator
        };
    }

    private async UniTask FinalizeGeneration()
    {
        await UniTask.Delay(100);

        if (currentPlanet != null)
        {
            currentPlanet.hasBeenVisited = true;
        }
        
        if (parallaxSwitcher != null)
        {
            parallaxSwitcher.ActivateParallaxForPlanet(currentPlanet.planetType);
        }
    }

    #region Public API
    public void AddTileToGrid(int x, int y, TileType tileType)
    {
        if (planetGrid == null)
        {
            Debug.LogError("Grid is not initialized!");
            return;
        }

        planetGrid.SetTile(x, y, tileType);

        if (chunkManager != null)
        {
            chunkManager.UpdateTile(x, y, tileType);
        }
    }

    public TileType GetTileAt(int x, int y)
    {
        if (planetGrid == null)
            return TileType.Air;

        return planetGrid.GetTile(x, y);
    }

    public bool IsValidCoordinate(int x, int y)
    {
        return x >= 0 && x < planetWidth && y >= 0 && y < planetHeight;
    }

    public void DestroyTileAt(Vector2 worldPosition)
    {
        Vector2Int gridPos = WorldToGridPosition(worldPosition);

        if (IsValidCoordinate(gridPos.x, gridPos.y))
        {
            AddTileToGrid(gridPos.x, gridPos.y, TileType.Air);

            if (currentPlanet != null)
            {
                currentPlanet.hasModifications = true;
            }
        }
    }

    public Vector2Int WorldToGridPosition(Vector2 worldPosition)
    {
        return new Vector2Int(
            Mathf.FloorToInt(worldPosition.x / tileSize),
            Mathf.FloorToInt(worldPosition.y / tileSize)
        );
    }

    public Vector2 GridToWorldPosition(int x, int y)
    {
        return new Vector2(x * tileSize, y * tileSize);
    }

    public PlanetTilesetConfig GetCurrentTileset()
    {
        return currentTileset;
    }
    #endregion
}

#region Grid System
public class PlanetGrid
{
    private TileType[,] tiles;
    private int width;
    private int height;
    private float tileSize;

    public int Width => width;
    public int Height => height;
    public float TileSize => tileSize;

    public PlanetGrid(int width, int height, float tileSize)
    {
        this.width = width;
        this.height = height;
        this.tileSize = tileSize;

        tiles = new TileType[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                tiles[x, y] = TileType.Air;
            }
        }
    }

    public void SetTile(int x, int y, TileType type)
    {
        if (x >= 0 && x < width && y >= 0 && y < height)
        {
            tiles[x, y] = type;
        }
    }

    public TileType GetTile(int x, int y)
    {
        if (x >= 0 && x < width && y >= 0 && y < height)
        {
            return tiles[x, y];
        }
        return TileType.Air;
    }
}

public enum TileType
{
    Air,
    Grass,
    Dirt,
    Stone,
    Sand,
    Water,
    Lava,
    IronOre,
    GoldOre,
    Coal,
    Tree,
    Bush,
    Flower
}
#endregion