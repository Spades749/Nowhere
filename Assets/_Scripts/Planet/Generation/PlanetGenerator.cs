using UnityEngine;
using Cysharp.Threading.Tasks;
using System;

public class PlanetGenerator : MonoBehaviour
{
    public static PlanetGenerator Instance { get; private set; }

    #region Planet Data
    [Header("Current Planet")]
    [SerializeField] private PlanetData currentPlanet;

    public PlanetData CurrentPlanet => currentPlanet;
    #endregion

    #region Generation Methods
    [Header("Generation Methods")]
    [SerializeField] private AquaticPlanetGenerator aquaticGenerator;
    [SerializeField] private DesertPlanetGenerator desertGenerator;
    [SerializeField] private RockyPlanetGenerator rockyGenerator;
    [SerializeField] private ForestPlanetGenerator forestGenerator;
    #endregion

    #region Grid System
    [Header("Grid Configuration")]
    [SerializeField] private int planetWidth = 512;
    [SerializeField] private int planetHeight = 512;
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
        // Get planet data from GameManager
        if (GameManager.Instance != null && GameManager.Instance.CurrentPlanet != null)
        {
            currentPlanet = GameManager.Instance.CurrentPlanet;

            // Adjust size based on planet size enum
            SetPlanetSizeFromData();

            // Start generation
            GeneratePlanet().Forget();
        }
        else
        {
            Debug.LogError("No planet data found! Cannot generate planet.");
        }
    }

    private void SetPlanetSizeFromData()
    {
        if (currentPlanet == null)
            return;

        switch (currentPlanet.size)
        {
            case PlanetSize.Small:
                planetWidth = 256;
                planetHeight = 256;
                break;
            case PlanetSize.Medium:
                planetWidth = 512;
                planetHeight = 512;
                break;
            case PlanetSize.Large:
                planetWidth = 1024;
                planetHeight = 1024;
                break;
        }

        Debug.Log($"Planet size set to: {planetWidth}x{planetHeight}");
    }

    public async UniTaskVoid GeneratePlanet()
    {
        if (isGenerating || isGenerated)
        {
            Debug.LogWarning("Planet is already being generated or has been generated!");
            return;
        }

        isGenerating = true;
        OnGenerationStarted?.Invoke(currentPlanet);

        Debug.Log($"=== GENERATING PLANET: {currentPlanet.planetName} ===");
        Debug.Log($"Type: {currentPlanet.planetType}");
        Debug.Log($"Seed: {currentPlanet.planetSeed}");
        Debug.Log($"Size: {planetWidth}x{planetHeight}");

        try
        {
            // Initialize grid
            await InitializeGrid();
            OnGenerationProgress?.Invoke(0.2f);

            // Initialize chunk manager
            InitializeChunkManager();
            OnGenerationProgress?.Invoke(0.3f);

            // Generate terrain based on planet type
            await GenerateTerrainByType();
            OnGenerationProgress?.Invoke(0.8f);

            // Finalize generation
            await FinalizeGeneration();
            OnGenerationProgress?.Invoke(1f);

            isGenerated = true;
            OnGenerationCompleted?.Invoke(currentPlanet);

            Debug.Log($"=== PLANET GENERATED SUCCESSFULLY ===");
        }
        catch (Exception e)
        {
            Debug.LogError($"Error generating planet: {e.Message}");
            isGenerating = false;
            throw;
        }
        finally
        {
            isGenerating = false;
        }
    }

    private async UniTask InitializeGrid()
    {
        planetGrid = new PlanetGrid(planetWidth, planetHeight, tileSize);
        Debug.Log($"Grid initialized: {planetWidth}x{planetHeight}");
        await UniTask.Yield();
    }

    private void InitializeChunkManager()
    {
        if (chunkManager == null)
        {
            chunkManager = gameObject.AddComponent<PlanetChunkManager>();
        }

        chunkManager.Initialize(this, chunkSize);
        Debug.Log($"Chunk manager initialized with chunk size: {chunkSize}");
    }

    private async UniTask GenerateTerrainByType()
    {
        PlanetGenerationMethod generator = GetGeneratorForType(currentPlanet.planetType);

        if (generator == null)
        {
            Debug.LogError($"No generator found for planet type: {currentPlanet.planetType}");
            return;
        }

        // Initialize generator
        generator.Initialize(this, currentPlanet.planetSeed);

        // Generate
        await generator.Generate();
    }

    private PlanetGenerationMethod GetGeneratorForType(PlanetType type)
    {
        return type switch
        {
            PlanetType.Aquatic => aquaticGenerator,
            PlanetType.Desert => desertGenerator,
            PlanetType.Rocky => rockyGenerator,
            PlanetType.Forest => forestGenerator,
            _ => null
        };
    }

    private async UniTask FinalizeGeneration()
    {
        // Post-processing, lighting, etc.
        await UniTask.Delay(100);

        // Mark planet as visited
        if (currentPlanet != null)
        {
            currentPlanet.hasBeenVisited = true;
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

        // Notify chunk manager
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

            // Mark planet as modified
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

        // Initialize with air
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

    // Terrain
    Grass,
    Dirt,
    Stone,
    Sand,

    // Liquids
    Water,
    Lava,

    // Resources
    IronOre,
    GoldOre,
    Coal,

    // Vegetation
    Tree,
    Bush,
    Flower
}
#endregion