using UnityEngine;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

public class SpaceGenerator : MonoBehaviour
{
    public static SpaceGenerator Instance { get; private set; }

    #region Generation Settings
    [Header("Chunk Settings")]
    [SerializeField] private int chunkSize = 100;
    [SerializeField] private int renderDistance = 3;

    [Header("Planet Prefabs")]
    [SerializeField] private GameObject aquaticPlanetPrefab;
    [SerializeField] private GameObject desertPlanetPrefab;
    [SerializeField] private GameObject rockyPlanetPrefab;
    [SerializeField] private GameObject forestPlanetPrefab;
    #endregion

    #region Runtime Data
    private Transform playerTransform;
    private Vector2Int currentPlayerChunk;
    private HashSet<Vector2Int> loadedChunks = new HashSet<Vector2Int>();
    private Dictionary<Vector2Int, SpaceChunk> chunkDictionary = new Dictionary<Vector2Int, SpaceChunk>();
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
        InitializeSpaceGenerator();
    }

    private void Update()
    {
        if (playerTransform != null)
        {
            UpdateChunks();
        }
    }

    private void InitializeSpaceGenerator()
    {
        var shipController = FindObjectOfType<ShipController>();
        if (shipController != null)
        {
            playerTransform = shipController.transform;
        }

        if (playerTransform != null)
        {
            currentPlayerChunk = WorldToChunkCoord(playerTransform.position);
            GenerateChunksAroundPlayer().Forget();
        }

        Debug.Log("Space Generator initialized");
    }

    private void UpdateChunks()
    {
        Vector2Int playerChunk = WorldToChunkCoord(playerTransform.position);

        if (playerChunk != currentPlayerChunk)
        {
            currentPlayerChunk = playerChunk;
            GenerateChunksAroundPlayer().Forget();
            UnloadDistantChunks();
        }
    }

    private async UniTaskVoid GenerateChunksAroundPlayer()
    {
        List<Vector2Int> chunksToLoad = new List<Vector2Int>();

        for (int x = -renderDistance; x <= renderDistance; x++)
        {
            for (int y = -renderDistance; y <= renderDistance; y++)
            {
                Vector2Int chunkCoord = currentPlayerChunk + new Vector2Int(x, y);

                if (!loadedChunks.Contains(chunkCoord))
                {
                    chunksToLoad.Add(chunkCoord);
                }
            }
        }

        foreach (var chunkCoord in chunksToLoad)
        {
            await GenerateChunk(chunkCoord);
        }
    }

    private async UniTask GenerateChunk(Vector2Int chunkCoord)
    {
        if (loadedChunks.Contains(chunkCoord))
            return;

        SpaceChunk chunk = new SpaceChunk
        {
            coordinate = chunkCoord,
            planets = new List<GameObject>()
        };

        Vector2 chunkWorldPos = ChunkToWorldCoord(chunkCoord);

        var planetsInChunk = UniverseManager.Instance.GetPlanetsInRadius(
            chunkWorldPos,
            chunkSize * 0.707f
        );

        foreach (var planetData in planetsInChunk)
        {
            Vector2Int planetChunk = WorldToChunkCoord(planetData.worldPosition);
            if (planetChunk == chunkCoord)
            {
                GameObject planetObj = InstantiatePlanet(planetData);
                if (planetObj != null)
                {
                    chunk.planets.Add(planetObj);
                }
            }
        }

        loadedChunks.Add(chunkCoord);
        chunkDictionary[chunkCoord] = chunk;

        await UniTask.Yield();
    }

    private GameObject InstantiatePlanet(PlanetData planetData)
    {
        GameObject prefab = GetPlanetPrefab(planetData.planetType);

        if (prefab == null)
        {
            Debug.LogWarning($"No prefab found for planet type: {planetData.planetType}");
            return null;
        }

        Vector3 position = new Vector3(planetData.worldPosition.x, planetData.worldPosition.y, 0f);
        GameObject planetObj = Instantiate(prefab, position, Quaternion.identity, transform);
        planetObj.name = planetData.planetName;

        float scale = GetPlanetScale(planetData.size);
        planetObj.transform.localScale = Vector3.one * scale;

        // Configure sprite
        var spriteRenderer = planetObj.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.sortingLayerName = "Default";
            spriteRenderer.sortingOrder = 0;
        }

        // CRITIQUE : Ajouter/configurer PlanetObject
        PlanetObject planetComponent = planetObj.GetComponent<PlanetObject>();
        if (planetComponent == null)
        {
            planetComponent = planetObj.AddComponent<PlanetObject>();
        }
        planetComponent.Data = planetData;

        // CRITIQUE : Ajouter CircleCollider2D si manquant
        CircleCollider2D collider = planetObj.GetComponent<CircleCollider2D>();
        if (collider == null)
        {
            collider = planetObj.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;
            collider.radius = 0.5f;
            Debug.Log($"[SpaceGenerator] CircleCollider2D added to {planetData.planetName}");
        }

        // CRITIQUE : Configurer le Physics Layer "Planet"
        int planetLayerIndex = LayerMask.NameToLayer("Planet");
        if (planetLayerIndex != -1)
        {
            planetObj.layer = planetLayerIndex;
            Debug.Log($"[SpaceGenerator] Planet '{planetData.planetName}' set to layer 'Planet' (index {planetLayerIndex})");
        }
        else
        {
            Debug.LogError("[SpaceGenerator] Layer 'Planet' not found! Create it in Project Settings > Tags and Layers");
            // Fallback sur Default
            planetObj.layer = 0;
        }

        return planetObj;
    }

    private GameObject GetPlanetPrefab(PlanetType type)
    {
        return type switch
        {
            PlanetType.Aquatic => aquaticPlanetPrefab,
            PlanetType.Desert => desertPlanetPrefab,
            PlanetType.Rocky => rockyPlanetPrefab,
            PlanetType.Forest => forestPlanetPrefab,
            _ => null
        };
    }

    private float GetPlanetScale(PlanetSize size)
    {
        return size switch
        {
            PlanetSize.Small => 1.5f,
            PlanetSize.Medium => 2.5f,
            PlanetSize.Large => 4.0f,
            _ => 2.0f
        };
    }

    private void UnloadDistantChunks()
    {
        List<Vector2Int> chunksToUnload = new List<Vector2Int>();

        foreach (var chunkCoord in loadedChunks)
        {
            float distance = Vector2Int.Distance(chunkCoord, currentPlayerChunk);

            if (distance > renderDistance + 1)
            {
                chunksToUnload.Add(chunkCoord);
            }
        }

        foreach (var chunkCoord in chunksToUnload)
        {
            UnloadChunk(chunkCoord);
        }
    }

    private void UnloadChunk(Vector2Int chunkCoord)
    {
        if (!chunkDictionary.ContainsKey(chunkCoord))
            return;

        SpaceChunk chunk = chunkDictionary[chunkCoord];

        foreach (var planetObj in chunk.planets)
        {
            if (planetObj != null)
            {
                Destroy(planetObj);
            }
        }

        loadedChunks.Remove(chunkCoord);
        chunkDictionary.Remove(chunkCoord);
    }

    #region Coordinate Conversion
    private Vector2Int WorldToChunkCoord(Vector2 worldPosition)
    {
        return new Vector2Int(
            Mathf.FloorToInt(worldPosition.x / chunkSize),
            Mathf.FloorToInt(worldPosition.y / chunkSize)
        );
    }

    private Vector2 ChunkToWorldCoord(Vector2Int chunkCoord)
    {
        return new Vector2(
            chunkCoord.x * chunkSize + chunkSize * 0.5f,
            chunkCoord.y * chunkSize + chunkSize * 0.5f
        );
    }
    #endregion

    #region Public API
    public void SetPlayer(Transform player)
    {
        playerTransform = player;
        currentPlayerChunk = WorldToChunkCoord(player.position);
        GenerateChunksAroundPlayer().Forget();
    }

    public List<PlanetData> GetVisiblePlanets()
    {
        List<PlanetData> visiblePlanets = new List<PlanetData>();

        foreach (var chunk in chunkDictionary.Values)
        {
            foreach (var planetObj in chunk.planets)
            {
                if (planetObj != null)
                {
                    var planetComponent = planetObj.GetComponent<PlanetObject>();
                    if (planetComponent != null && planetComponent.Data != null)
                    {
                        visiblePlanets.Add(planetComponent.Data);
                    }
                }
            }
        }

        return visiblePlanets;
    }
    #endregion

    #region Debug
    private void OnDrawGizmos()
    {
        if (!Application.isPlaying)
            return;

        Gizmos.color = Color.green;
        foreach (var chunkCoord in loadedChunks)
        {
            Vector2 worldPos = ChunkToWorldCoord(chunkCoord);
            Gizmos.DrawWireCube(worldPos, Vector2.one * chunkSize);
        }

        if (playerTransform != null)
        {
            Gizmos.color = Color.yellow;
            Vector2 playerChunkWorld = ChunkToWorldCoord(currentPlayerChunk);
            Gizmos.DrawWireCube(playerChunkWorld, Vector2.one * chunkSize);
        }
    }
    #endregion
}

#region Data Structures
public class SpaceChunk
{
    public Vector2Int coordinate;
    public List<GameObject> planets;
}
#endregion