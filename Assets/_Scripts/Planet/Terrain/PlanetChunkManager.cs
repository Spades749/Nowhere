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
    [SerializeField] private TileBase[] tileAssets; // Assign in Inspector

    private Dictionary<TileType, TileBase> tileDictionary;
    #endregion

    #region Player Tracking
    private Transform playerTransform;
    private Vector2Int currentPlayerChunk;
    private int renderDistance = 2; // Chunks around player
    #endregion

    public void Initialize(PlanetGenerator generator, int size)
    {
        planetGenerator = generator;
        chunkSize = size;

        InitializeTilemap();
        InitializeTileDictionary();

        Debug.Log($"PlanetChunkManager initialized with chunk size: {chunkSize}");
    }

    private void Start()
    {
        // Find player
        var playerController = FindObjectOfType<PlayerController>();
        if (playerController != null)
        {
            playerTransform = playerController.transform;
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
            // Create tilemap hierarchy
            GameObject tilemapObj = new GameObject("Tilemap");
            tilemapObj.transform.SetParent(transform);

            Grid grid = tilemapObj.AddComponent<Grid>();
            grid.cellSize = Vector3.one;

            GameObject tilemapChild = new GameObject("Ground");
            tilemapChild.transform.SetParent(tilemapObj.transform);

            tilemap = tilemapChild.AddComponent<Tilemap>();
            tilemapChild.AddComponent<TilemapRenderer>();

            Debug.Log("Tilemap created");
        }
    }

    private void InitializeTileDictionary()
    {
        tileDictionary = new Dictionary<TileType, TileBase>();

        // Map TileType to TileBase assets
        // You'll need to assign these in the Inspector
        if (tileAssets != null && tileAssets.Length > 0)
        {
            // Example mapping (adjust based on your asset order)
            tileDictionary[TileType.Grass] = tileAssets[0];
            tileDictionary[TileType.Dirt] = tileAssets[1];
            tileDictionary[TileType.Stone] = tileAssets[2];
            tileDictionary[TileType.Sand] = tileAssets[3];
            tileDictionary[TileType.Water] = tileAssets[4];
            // Add more mappings...

            Debug.Log($"Tile dictionary initialized with {tileDictionary.Count} tiles");
        }
        else
        {
            Debug.LogWarning("No tile assets assigned! Assign TileBase assets in Inspector.");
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

        // Calculate which chunks should be visible
        for (int x = -renderDistance; x <= renderDistance; x++)
        {
            for (int y = -renderDistance; y <= renderDistance; y++)
            {
                Vector2Int chunkCoord = currentPlayerChunk + new Vector2Int(x, y);
                chunksToRender.Add(chunkCoord);

                // Render chunk if not already rendered
                if (!chunks.ContainsKey(chunkCoord))
                {
                    RenderChunk(chunkCoord);
                }
            }
        }

        // Hide distant chunks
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

        // Calculate world bounds of chunk
        int startX = chunkCoord.x * chunkSize;
        int startY = chunkCoord.y * chunkSize;
        int endX = Mathf.Min(startX + chunkSize, planetGenerator.Grid.Width);
        int endY = Mathf.Min(startY + chunkSize, planetGenerator.Grid.Height);

        // Render tiles in chunk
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

        // Calculate world bounds
        int startX = chunkCoord.x * chunkSize;
        int startY = chunkCoord.y * chunkSize;
        int endX = startX + chunkSize;
        int endY = startY + chunkSize;

        // Clear tiles in chunk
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
        if (tilemap == null || tileDictionary == null)
            return;

        Vector3Int tilePos = new Vector3Int(x, y, 0);

        if (tileType == TileType.Air)
        {
            tilemap.SetTile(tilePos, null);
        }
        else if (tileDictionary.ContainsKey(tileType))
        {
            tilemap.SetTile(tilePos, tileDictionary[tileType]);
        }
        else
        {
            // Fallback: render as debug color
            Debug.LogWarning($"No tile asset for TileType: {tileType}");
        }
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
        chunks.Clear();
        tilemap.ClearAllTiles();
        RenderChunksAroundPlayer();
    }
    #endregion

    #region Debug
    private void OnDrawGizmos()
    {
        if (!Application.isPlaying || planetGenerator == null)
            return;

        // Draw chunk boundaries
        Gizmos.color = Color.cyan;
        foreach (var chunkCoord in chunks.Keys)
        {
            Vector2 worldPos = new Vector2(
                chunkCoord.x * chunkSize * planetGenerator.Grid.TileSize,
                chunkCoord.y * chunkSize * planetGenerator.Grid.TileSize
            );

            Vector2 size = Vector2.one * chunkSize * planetGenerator.Grid.TileSize;

            Gizmos.DrawWireCube(worldPos + size * 0.5f, size);
        }

        // Draw player chunk
        if (playerTransform != null)
        {
            Gizmos.color = Color.yellow;
            Vector2 playerChunkWorld = new Vector2(
                currentPlayerChunk.x * chunkSize * planetGenerator.Grid.TileSize,
                currentPlayerChunk.y * chunkSize * planetGenerator.Grid.TileSize
            );

            Vector2 size = Vector2.one * chunkSize * planetGenerator.Grid.TileSize;
            Gizmos.DrawWireCube(playerChunkWorld + size * 0.5f, size);
        }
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