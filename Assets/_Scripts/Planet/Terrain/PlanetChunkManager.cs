using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Tilemaps;

public class PlanetChunkManager : MonoBehaviour
{
    #region Chunk Data
    private PlanetGenerator planetGenerator;
    private int chunkSize;
    private Dictionary<Vector2Int, PlanetChunk> chunks = new Dictionary<Vector2Int, PlanetChunk>();
    #endregion

    #region Tilemap
    [Header("Tilemap")]
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private TilemapCollider2D tilemapCollider;

    private PlanetTilesetConfig tilesetConfig;
    private TileAutotiler autotiler;
    #endregion

    #region Player Tracking
    private Transform playerTransform;
    private Vector2Int currentPlayerChunk;
    private int renderDistance = 3;
    #endregion

    public void Initialize(PlanetGenerator generator, int size, PlanetTilesetConfig config)
    {
        planetGenerator = generator;
        chunkSize = size;
        tilesetConfig = config;

        InitializeTilemap();

        if (tilesetConfig != null && planetGenerator.CurrentPlanet != null)
        {
            autotiler = new TileAutotiler(tilesetConfig, planetGenerator.CurrentPlanet.planetSeed);
        }

        Debug.Log($"PlanetChunkManager initialized with chunk size: {chunkSize}");
    }

    private void Start()
    {
        var playerController = FindObjectOfType<PlayerController>();
        if (playerController != null)
        {
            playerTransform = playerController.transform;
        }
        else
        {
            Debug.LogWarning("PlayerController not found!");
        }
    }

    private void Update()
    {
        if (playerTransform != null)
        {
            UpdateChunks();
        }
    }

    private void InitializeTilemap()
    {
        if (tilemap == null)
        {
            GameObject tilemapObj = new GameObject("Tilemap");
            tilemapObj.transform.SetParent(transform);

            Grid grid = tilemapObj.AddComponent<Grid>();
            grid.cellSize = Vector3.one;

            GameObject tilemapChild = new GameObject("Terrain");
            tilemapChild.transform.SetParent(tilemapObj.transform);

            tilemap = tilemapChild.AddComponent<Tilemap>();
            var renderer = tilemapChild.AddComponent<TilemapRenderer>();
            renderer.sortingLayerName = "Decoration";
            renderer.sortingOrder = 10;

            // === AJOUT CRITIQUE : TilemapCollider2D ===
            tilemapCollider = tilemapChild.AddComponent<TilemapCollider2D>();

            // Configuration du collider
            tilemapCollider.maximumTileChangeCount = 1000;

            // Ajoute un CompositeCollider2D pour optimiser les collisions
            var compositeCollider = tilemapChild.AddComponent<CompositeCollider2D>();
            compositeCollider.geometryType = CompositeCollider2D.GeometryType.Polygons;

            // Configure le Rigidbody2D requis par CompositeCollider2D
            var rb = tilemapChild.GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                rb = tilemapChild.AddComponent<Rigidbody2D>();
            }
            rb.bodyType = RigidbodyType2D.Static;

            // Connecte le TilemapCollider au CompositeCollider
            tilemapCollider.usedByComposite = true;

            // === CORRECTION : Configure le layer pour les collisions ===
            int groundLayer = LayerMask.NameToLayer("Ground");
            if (groundLayer != -1)
            {
                // Le layer "Ground" existe, on l'utilise
                tilemapChild.layer = groundLayer;
                Debug.Log("Tilemap layer set to 'Ground'");
            }
            else
            {
                // Le layer "Ground" n'existe pas, on utilise "Default"
                tilemapChild.layer = 0; // Layer "Default"
                Debug.LogWarning("Layer 'Ground' not found! Using 'Default' layer. For better collision organization, create a 'Ground' layer in Edit > Project Settings > Tags and Layers");
            }

            Debug.Log("Tilemap with collisions created successfully!");
        }
        else
        {
            // Si le tilemap existe deja, verifie qu'il a un collider
            if (tilemapCollider == null)
            {
                tilemapCollider = tilemap.GetComponent<TilemapCollider2D>();
                if (tilemapCollider == null)
                {
                    tilemapCollider = tilemap.gameObject.AddComponent<TilemapCollider2D>();
                    Debug.Log("TilemapCollider2D added to existing tilemap");
                }
            }
        }
    }

    private void UpdateChunks()
    {
        Vector2Int playerChunk = WorldToChunkCoord(playerTransform.position);

        if (playerChunk != currentPlayerChunk)
        {
            currentPlayerChunk = playerChunk;
            RenderChunksAroundPlayer();
        }
    }

    private void RenderChunksAroundPlayer()
    {
        HashSet<Vector2Int> chunksToRender = new HashSet<Vector2Int>();

        for (int x = -renderDistance; x <= renderDistance; x++)
        {
            for (int y = -renderDistance; y <= renderDistance; y++)
            {
                Vector2Int chunkCoord = currentPlayerChunk + new Vector2Int(x, y);
                chunksToRender.Add(chunkCoord);

                if (!chunks.ContainsKey(chunkCoord))
                {
                    RenderChunk(chunkCoord);
                }
            }
        }

        List<Vector2Int> chunksToHide = new List<Vector2Int>();
        foreach (var chunkCoord in chunks.Keys)
        {
            if (!chunksToRender.Contains(chunkCoord))
            {
                chunksToHide.Add(chunkCoord);
            }
        }

        foreach (var chunkCoord in chunksToHide)
        {
            HideChunk(chunkCoord);
        }
    }

    private void RenderChunk(Vector2Int chunkCoord)
    {
        PlanetChunk chunk = new PlanetChunk
        {
            coordinate = chunkCoord,
            isVisible = true
        };

        int startX = chunkCoord.x * chunkSize;
        int startY = chunkCoord.y * chunkSize;
        int endX = Mathf.Min(startX + chunkSize, planetGenerator.Grid.Width);
        int endY = Mathf.Min(startY + chunkSize, planetGenerator.Grid.Height);

        for (int x = startX; x < endX; x++)
        {
            for (int y = startY; y < endY; y++)
            {
                TileType tileType = planetGenerator.GetTileAt(x, y);

                if (tileType != TileType.Air)
                {
                    RenderTileAt(x, y, tileType);
                }
            }
        }

        chunks[chunkCoord] = chunk;
    }

    private void HideChunk(Vector2Int chunkCoord)
    {
        if (!chunks.ContainsKey(chunkCoord))
            return;

        int startX = chunkCoord.x * chunkSize;
        int startY = chunkCoord.y * chunkSize;
        int endX = startX + chunkSize;
        int endY = startY + chunkSize;

        for (int x = startX; x < endX; x++)
        {
            for (int y = startY; y < endY; y++)
            {
                Vector3Int tilePos = new Vector3Int(x, y, 0);
                tilemap.SetTile(tilePos, null);
            }
        }

        chunks.Remove(chunkCoord);
    }

    public void UpdateTile(int x, int y, TileType tileType)
    {
        RenderTileAt(x, y, tileType);
    }

    private void RenderTileAt(int x, int y, TileType tileType)
    {
        if (tilemap == null)
            return;

        Vector3Int tilePos = new Vector3Int(x, y, 0);

        if (tileType == TileType.Air)
        {
            tilemap.SetTile(tilePos, null);
            return;
        }

        if (autotiler != null && tilesetConfig != null)
        {
            TileCategory category = GetTileCategory(tileType);
            Tile tile = autotiler.GetTileForPosition(x, y, planetGenerator, category);

            if (tile != null)
            {
                tilemap.SetTile(tilePos, tile);
            }
        }
    }

    private TileCategory GetTileCategory(TileType tileType)
    {
        return tileType switch
        {
            TileType.Grass => TileCategory.Surface,
            TileType.Sand => TileCategory.Surface,
            TileType.Dirt => TileCategory.Underground,
            TileType.Stone => TileCategory.Stone,
            TileType.IronOre => TileCategory.Ore,
            TileType.GoldOre => TileCategory.Ore,
            TileType.Coal => TileCategory.Ore,
            _ => TileCategory.Surface
        };
    }

    private Vector2Int WorldToChunkCoord(Vector2 worldPosition)
    {
        int x = Mathf.FloorToInt(worldPosition.x / (chunkSize * planetGenerator.Grid.TileSize));
        int y = Mathf.FloorToInt(worldPosition.y / (chunkSize * planetGenerator.Grid.TileSize));
        return new Vector2Int(x, y);
    }

    #region Public API
    public void SetRenderDistance(int distance)
    {
        renderDistance = Mathf.Max(1, distance);
        RenderChunksAroundPlayer();
    }

    public void RefreshAllChunks()
    {
        Debug.Log("Clearing and regenerating all chunks with proper autotiling and collisions...");

        chunks.Clear();
        tilemap.ClearAllTiles();

        if (playerTransform != null)
        {
            RenderChunksAroundPlayer();
        }
        else
        {
            Vector2Int centerChunk = new Vector2Int(0, 0);
            for (int x = -renderDistance; x <= renderDistance; x++)
            {
                for (int y = -renderDistance; y <= renderDistance; y++)
                {
                    RenderChunk(centerChunk + new Vector2Int(x, y));
                }
            }
        }

        Debug.Log("Chunks refreshed successfully with collisions!");
    }

    public void UpdateTilesetConfig(PlanetTilesetConfig newConfig)
    {
        tilesetConfig = newConfig;
        if (autotiler != null && planetGenerator.CurrentPlanet != null)
        {
            autotiler.UpdateTilesetConfig(newConfig);
        }
        RefreshAllChunks();
    }
    #endregion
}

#region Data Structures
public class PlanetChunk
{
    public Vector2Int coordinate;
    public bool isVisible;
}
#endregion