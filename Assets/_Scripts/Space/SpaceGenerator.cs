using UnityEngine;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

public class SpaceGenerator : MonoBehaviour
{
    public static SpaceGenerator Instance { get; private set; }

    #region Generation Settings
    [Header("Chunk Settings")]
    [SerializeField] private int chunkSize = 100;
    [SerializeField] private int renderDistance = 3; // Chunks autour du joueur

    [Header("Planet Prefabs")]
    [SerializeField] private GameObject aquaticPlanetPrefab;
    [SerializeField] private GameObject desertPlanetPrefab;
    [SerializeField] private GameObject rockyPlanetPrefab;
    [SerializeField] private GameObject forestPlanetPrefab;

    [Header("Background")]
    [SerializeField] private Material spaceBackgroundMaterial;
    [SerializeField] private GameObject starFieldPrefab;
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
        // Find player
        var shipController = FindObjectOfType<ShipController>();
        if (shipController != null)
        {
            playerTransform = shipController.transform;
        }

        // Generate background
        GenerateStarField();

        // Generate initial chunks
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

        // Calculer les chunks à charger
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

        // Charger les chunks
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

        // Générer les planètes dans ce chunk
        Vector2 chunkWorldPos = ChunkToWorldCoord(chunkCoord);

        var planetsInChunk = UniverseManager.Instance.GetPlanetsInRadius(
            chunkWorldPos,
            chunkSize * 0.707f // Diagonale du chunk
        );

        foreach (var planetData in planetsInChunk)
        {
            // Vérifier si la planète est bien dans ce chunk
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
            Debug.LogWarning($"No prefab for planet type: {planetData.planetType}");
            return null;
        }

        GameObject planetObj = Instantiate(prefab, planetData.worldPosition, Quaternion.identity, transform);
        planetObj.name = planetData.planetName;

        // Ajouter un component pour stocker les données
        PlanetObject planetComponent = planetObj.AddComponent<PlanetObject>();
        planetComponent.planetData = planetData;

        // Scale basé sur la taille
        float scale = GetPlanetScale(planetData.size);
        planetObj.transform.localScale = Vector3.one * scale;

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

        // Détruire tous les objets du chunk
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

    private void GenerateStarField()
    {
        if (starFieldPrefab != null)
        {
            GameObject starField = Instantiate(starFieldPrefab, Vector3.zero, Quaternion.identity);
            starField.name = "StarField";
            starField.transform.SetParent(transform);
        }

        // TODO: Ajouter un shader procédural pour les étoiles en background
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
                    if (planetComponent != null)
                    {
                        visiblePlanets.Add(planetComponent.planetData);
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

        // Draw loaded chunks
        Gizmos.color = Color.green;
        foreach (var chunkCoord in loadedChunks)
        {
            Vector2 worldPos = ChunkToWorldCoord(chunkCoord);
            Gizmos.DrawWireCube(worldPos, Vector2.one * chunkSize);
        }

        // Draw current player chunk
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

public class PlanetObject : MonoBehaviour
{
    public PlanetData planetData;

    private void OnMouseEnter()
    {
        // TODO: Show planet info UI
        Debug.Log($"Hovering: {planetData.planetName}");
    }

    private void OnMouseExit()
    {
        // TODO: Hide planet info UI
    }
}
#endregion