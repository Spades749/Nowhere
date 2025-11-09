using UnityEngine;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

public class UniverseManager : MonoBehaviour
{
    public static UniverseManager Instance { get; private set; }

    #region Universe Data
    [Header("Universe Configuration")]
    [SerializeField] private string universeSeed = "";
    [SerializeField] private bool useRandomSeed = true;

    private int seedHash;
    private Dictionary<Vector2Int, PlanetData> generatedPlanets = new Dictionary<Vector2Int, PlanetData>();

    public string UniverseSeed => universeSeed;
    public int SeedHash => seedHash;
    #endregion

    #region Planet Generation Settings
    [Header("Planet Generation")]
    [SerializeField] private float planetDensity = 0.1f; // 10% de chance par chunk
    [SerializeField] private int spaceChunkSize = 100; // Taille d'un chunk spatial
    [SerializeField] private float minDistanceBetweenPlanets = 50f;

    [Header("Planet Types Distribution")]
    [SerializeField] private float aquaticChance = 0.25f;
    [SerializeField] private float desertChance = 0.25f;
    [SerializeField] private float rockyChance = 0.25f;
    [SerializeField] private float forestChance = 0.25f;
    #endregion

    #region Events
    public System.Action<PlanetData> OnPlanetGenerated;
    public System.Action<string> OnUniverseSeedChanged;
    #endregion

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeUniverse();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeUniverse()
    {
        // Charger la seed depuis les préférences si elle existe
        if (PlayerPreferences.Instance != null &&
            !string.IsNullOrEmpty(PlayerPreferences.Instance.Data.currentUniverseSeed))
        {
            universeSeed = PlayerPreferences.Instance.Data.currentUniverseSeed;
            useRandomSeed = false;
        }
        else if (useRandomSeed)
        {
            GenerateNewUniverseSeed();
        }

        SetUniverseSeed(universeSeed);
        Debug.Log($"Universe initialized with seed: {universeSeed}");
    }

    public void GenerateNewUniverseSeed()
    {
        universeSeed = System.Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
        SetUniverseSeed(universeSeed);
    }

    public void SetUniverseSeed(string seed)
    {
        if (string.IsNullOrEmpty(seed))
        {
            GenerateNewUniverseSeed();
            return;
        }

        universeSeed = seed;
        seedHash = seed.GetHashCode();

        // Sauvegarder dans les préférences
        if (PlayerPreferences.Instance != null)
        {
            PlayerPreferences.Instance.SetCurrentUniverseSeed(universeSeed);
        }

        // Clear les planètes générées pour forcer une nouvelle génération
        generatedPlanets.Clear();

        OnUniverseSeedChanged?.Invoke(universeSeed);
        Debug.Log($"Universe seed set to: {universeSeed} (hash: {seedHash})");
    }

    /// <summary>
    /// Génère ou récupère une planète à une position donnée dans l'espace
    /// Utilise la seed de l'univers pour garantir la cohérence
    /// </summary>
    public PlanetData GetOrGeneratePlanetAt(Vector2 worldPosition)
    {
        Vector2Int chunkCoord = WorldToChunkCoord(worldPosition);

        // Vérifier si cette planète existe déjà en mémoire
        if (generatedPlanets.ContainsKey(chunkCoord))
        {
            return generatedPlanets[chunkCoord];
        }

        // Vérifier si une planète doit être générée à cette position
        if (!ShouldGeneratePlanetAt(chunkCoord))
        {
            return null;
        }

        // Générer une nouvelle planète
        PlanetData planet = GeneratePlanet(chunkCoord, worldPosition);
        generatedPlanets[chunkCoord] = planet;

        OnPlanetGenerated?.Invoke(planet);

        return planet;
    }

    private bool ShouldGeneratePlanetAt(Vector2Int chunkCoord)
    {
        // Utiliser la seed + coordonnées du chunk pour déterminer si une planète existe
        int localSeed = CombineSeeds(seedHash, chunkCoord.x, chunkCoord.y);
        System.Random rng = new System.Random(localSeed);

        return rng.NextDouble() < planetDensity;
    }

    private PlanetData GeneratePlanet(Vector2Int chunkCoord, Vector2 worldPosition)
    {
        int localSeed = CombineSeeds(seedHash, chunkCoord.x, chunkCoord.y);
        System.Random rng = new System.Random(localSeed);

        PlanetData planet = new PlanetData
        {
            chunkCoordinate = chunkCoord,
            worldPosition = worldPosition,
            planetSeed = localSeed,
            planetType = DeterminePlanetType(rng),
            planetName = GeneratePlanetName(rng),
            size = DeterminePlanetSize(rng)
        };

        Debug.Log($"Generated planet '{planet.planetName}' ({planet.planetType}) at {chunkCoord}");

        return planet;
    }

    private PlanetType DeterminePlanetType(System.Random rng)
    {
        float roll = (float)rng.NextDouble();

        if (roll < aquaticChance)
            return PlanetType.Aquatic;
        else if (roll < aquaticChance + desertChance)
            return PlanetType.Desert;
        else if (roll < aquaticChance + desertChance + rockyChance)
            return PlanetType.Rocky;
        else
            return PlanetType.Forest;
    }

    private PlanetSize DeterminePlanetSize(System.Random rng)
    {
        float roll = (float)rng.NextDouble();

        if (roll < 0.2f)
            return PlanetSize.Small;   // 256x256
        else if (roll < 0.7f)
            return PlanetSize.Medium;  // 512x512
        else
            return PlanetSize.Large;   // 1024x1024
    }

    private string GeneratePlanetName(System.Random rng)
    {
        string[] prefixes = { "Nova", "Stella", "Terra", "Aqua", "Geo", "Aether", "Cosmo", "Pyro" };
        string[] suffixes = { "Prime", "Minor", "Major", "Alpha", "Beta", "Gamma", "Delta", "Omega" };

        string prefix = prefixes[rng.Next(prefixes.Length)];
        string suffix = suffixes[rng.Next(suffixes.Length)];
        int number = rng.Next(100, 999);

        return $"{prefix}-{number}-{suffix}";
    }

    /// <summary>
    /// Récupère toutes les planètes dans un rayon autour d'une position
    /// </summary>
    public List<PlanetData> GetPlanetsInRadius(Vector2 center, float radius)
    {
        List<PlanetData> planetsInRadius = new List<PlanetData>();

        // Calculer les chunks à vérifier
        int chunkRadius = Mathf.CeilToInt(radius / spaceChunkSize) + 1;
        Vector2Int centerChunk = WorldToChunkCoord(center);

        for (int x = -chunkRadius; x <= chunkRadius; x++)
        {
            for (int y = -chunkRadius; y <= chunkRadius; y++)
            {
                Vector2Int chunkCoord = centerChunk + new Vector2Int(x, y);
                Vector2 chunkWorldPos = ChunkToWorldCoord(chunkCoord);

                PlanetData planet = GetOrGeneratePlanetAt(chunkWorldPos);

                if (planet != null && Vector2.Distance(center, planet.worldPosition) <= radius)
                {
                    planetsInRadius.Add(planet);
                }
            }
        }

        return planetsInRadius;
    }

    #region Coordinate Conversion
    private Vector2Int WorldToChunkCoord(Vector2 worldPosition)
    {
        return new Vector2Int(
            Mathf.FloorToInt(worldPosition.x / spaceChunkSize),
            Mathf.FloorToInt(worldPosition.y / spaceChunkSize)
        );
    }

    private Vector2 ChunkToWorldCoord(Vector2Int chunkCoord)
    {
        return new Vector2(
            chunkCoord.x * spaceChunkSize + spaceChunkSize * 0.5f,
            chunkCoord.y * spaceChunkSize + spaceChunkSize * 0.5f
        );
    }
    #endregion

    #region Seed Helpers
    private int CombineSeeds(params int[] seeds)
    {
        int hash = 17;
        foreach (int seed in seeds)
        {
            hash = hash * 31 + seed;
        }
        return hash;
    }
    #endregion

    #region Debug
    public void DebugPrintUniverseInfo()
    {
        Debug.Log($"=== UNIVERSE INFO ===");
        Debug.Log($"Seed: {universeSeed}");
        Debug.Log($"Seed Hash: {seedHash}");
        Debug.Log($"Generated Planets: {generatedPlanets.Count}");
        Debug.Log($"=====================");
    }
    #endregion
}

#region Data Structures
[System.Serializable]
public class PlanetData
{
    public Vector2Int chunkCoordinate;
    public Vector2 worldPosition;
    public int planetSeed;
    public PlanetType planetType;
    public string planetName;
    public PlanetSize size;

    // Runtime data
    public bool hasBeenVisited = false;
    public bool hasModifications = false;
}

public enum PlanetType
{
    Aquatic,
    Desert,
    Rocky,
    Forest
}

public enum PlanetSize
{
    Small,   // 256x256
    Medium,  // 512x512
    Large    // 1024x1024
}
#endregion