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
    private Dictionary<Vector2Int, List<PlanetData>> generatedPlanets = new Dictionary<Vector2Int, List<PlanetData>>();

    public string UniverseSeed => universeSeed;
    public int SeedHash => seedHash;
    public int CurrentSeed => seedHash;
    #endregion

    #region Planet Generation Settings
    [Header("Planet Generation - Enhanced")]
    [SerializeField] private int spaceChunkSize = 100;
    [SerializeField] private float minDistanceBetweenPlanets = 30f;
    [SerializeField] private int maxPlanetsPerChunk = 3;
    [SerializeField] private float basePlanetDensity = 0.4f;

    [Header("Noise Settings for Density Variation")]
    [SerializeField] private float noiseScale = 0.05f;
    [SerializeField] private float noiseDensityMultiplier = 2.0f;

    [Header("Planet Types Distribution")]
    [SerializeField] private float aquaticChance = 0.25f;
    [SerializeField] private float desertChance = 0.25f;
    [SerializeField] private float rockyChance = 0.25f;
    [SerializeField] private float forestChance = 0.25f;

    [Header("Debug")]
    [SerializeField] private bool showPlanetTypeDistribution = false;
    [SerializeField] private bool showGenerationDebug = false;
    #endregion

    #region Events
    public System.Action<PlanetData> OnPlanetGenerated;
    public System.Action<string> OnUniverseSeedChanged;
    #endregion

    private Dictionary<PlanetType, int> planetTypeCount = new Dictionary<PlanetType, int>
    {
        { PlanetType.Aquatic, 0 },
        { PlanetType.Desert, 0 },
        { PlanetType.Rocky, 0 },
        { PlanetType.Forest, 0 }
    };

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

    public void InitializeUniverse(string savedSeedHash)
    {
        if (string.IsNullOrEmpty(savedSeedHash))
        {
            GenerateNewUniverseSeed();
            return;
        }

        universeSeed = savedSeedHash;
        SetUniverseSeed(savedSeedHash);
        Debug.Log($"Universe loaded from save with seed: {savedSeedHash}");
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

        if (PlayerPreferences.Instance != null)
        {
            PlayerPreferences.Instance.SetCurrentUniverseSeed(universeSeed);
        }

        generatedPlanets.Clear();

        planetTypeCount[PlanetType.Aquatic] = 0;
        planetTypeCount[PlanetType.Desert] = 0;
        planetTypeCount[PlanetType.Rocky] = 0;
        planetTypeCount[PlanetType.Forest] = 0;

        OnUniverseSeedChanged?.Invoke(universeSeed);
        Debug.Log($"Universe seed set to: {universeSeed} (hash: {seedHash})");
    }

    public List<PlanetData> GetPlanetsInRadius(Vector2 center, float radius)
    {
        List<PlanetData> planetsInRadius = new List<PlanetData>();

        int chunkRadius = Mathf.CeilToInt(radius / spaceChunkSize) + 1;
        Vector2Int centerChunk = WorldToChunkCoord(center);

        for (int x = -chunkRadius; x <= chunkRadius; x++)
        {
            for (int y = -chunkRadius; y <= chunkRadius; y++)
            {
                Vector2Int chunkCoord = centerChunk + new Vector2Int(x, y);

                List<PlanetData> chunkPlanets = GetOrGeneratePlanetsInChunk(chunkCoord);

                foreach (PlanetData planet in chunkPlanets)
                {
                    if (Vector2.Distance(center, planet.worldPosition) <= radius)
                    {
                        planetsInRadius.Add(planet);
                    }
                }
            }
        }

        return planetsInRadius;
    }

    private List<PlanetData> GetOrGeneratePlanetsInChunk(Vector2Int chunkCoord)
    {
        if (generatedPlanets.ContainsKey(chunkCoord))
        {
            return generatedPlanets[chunkCoord];
        }

        List<PlanetData> planets = GeneratePlanetsInChunk(chunkCoord);
        generatedPlanets[chunkCoord] = planets;

        foreach (PlanetData planet in planets)
        {
            OnPlanetGenerated?.Invoke(planet);
        }

        return planets;
    }

    private List<PlanetData> GeneratePlanetsInChunk(Vector2Int chunkCoord)
    {
        List<PlanetData> planets = new List<PlanetData>();

        int chunkSeed = CombineSeeds(seedHash, chunkCoord.x, chunkCoord.y);
        System.Random rng = new System.Random(chunkSeed);

        // ✅ CALCUL DE LA DENSITÉ AVEC PERLIN NOISE
        float chunkWorldX = chunkCoord.x * spaceChunkSize;
        float chunkWorldY = chunkCoord.y * spaceChunkSize;

        float noiseValue = Mathf.PerlinNoise(
            chunkWorldX * noiseScale + seedHash * 0.001f,
            chunkWorldY * noiseScale + seedHash * 0.001f
        );

        // Densité varie entre basePlanetDensity et basePlanetDensity * noiseDensityMultiplier
        float chunkDensity = basePlanetDensity * (1.0f + noiseValue * noiseDensityMultiplier);

        if (showGenerationDebug)
        {
            Debug.Log($"Chunk {chunkCoord}: noise={noiseValue:F2}, density={chunkDensity:F2}");
        }

        // ✅ DÉTERMINER LE NOMBRE DE PLANÈTES DANS CE CHUNK
        int planetCount = 0;
        for (int i = 0; i < maxPlanetsPerChunk; i++)
        {
            if (rng.NextDouble() < chunkDensity)
            {
                planetCount++;
            }
        }

        if (planetCount == 0)
            return planets;

        // ✅ GÉNÉRER DES POSITIONS AVEC JITTER + POISSON DISK
        List<Vector2> positions = GeneratePlanetPositions(chunkCoord, planetCount, rng);

        // ✅ CRÉER UNE PLANÈTE POUR CHAQUE POSITION
        for (int i = 0; i < positions.Count; i++)
        {
            int planetSeed = CombineSeeds(chunkSeed, i, 777);

            PlanetData planet = new PlanetData
            {
                chunkCoordinate = chunkCoord,
                worldPosition = positions[i],
                planetSeed = planetSeed,
                planetType = DeterminePlanetType(new System.Random(CombineSeeds(planetSeed, 42))),
                planetName = GeneratePlanetName(new System.Random(CombineSeeds(planetSeed, 84))),
                size = DeterminePlanetSize(new System.Random(CombineSeeds(planetSeed, 126)))
            };

            planets.Add(planet);
            planetTypeCount[planet.planetType]++;

            // Debug.Log($"Generated planet '{planet.planetName}' ({planet.planetType}) at {planet.worldPosition}");
        }

        if (showPlanetTypeDistribution && GetTotalPlanetCount() % 20 == 0)
        {
            PrintPlanetDistribution();
        }

        return planets;
    }

    private List<Vector2> GeneratePlanetPositions(Vector2Int chunkCoord, int count, System.Random rng)
    {
        List<Vector2> positions = new List<Vector2>();
        Vector2 chunkWorldPos = ChunkToWorldCoord(chunkCoord);
        float halfSize = spaceChunkSize * 0.5f;

        // ✅ MÉTHODE : POISSON DISK SAMPLING SIMPLIFIÉ
        int maxAttempts = 30;

        for (int i = 0; i < count; i++)
        {
            Vector2 newPos = Vector2.zero;
            bool validPosition = false;

            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                // Position aléatoire dans le chunk avec marge
                float margin = minDistanceBetweenPlanets * 0.5f;
                float randomX = (float)(rng.NextDouble() * (spaceChunkSize - margin * 2) - halfSize + margin);
                float randomY = (float)(rng.NextDouble() * (spaceChunkSize - margin * 2) - halfSize + margin);

                newPos = chunkWorldPos + new Vector2(randomX, randomY);

                // Vérifier distance avec planètes existantes dans ce chunk
                validPosition = true;
                foreach (Vector2 existingPos in positions)
                {
                    if (Vector2.Distance(newPos, existingPos) < minDistanceBetweenPlanets)
                    {
                        validPosition = false;
                        break;
                    }
                }

                if (validPosition)
                    break;
            }

            if (validPosition)
            {
                positions.Add(newPos);
            }
        }

        return positions;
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
            return PlanetSize.Small;
        else if (roll < 0.7f)
            return PlanetSize.Medium;
        else
            return PlanetSize.Large;
    }

    private string GeneratePlanetName(System.Random rng)
    {
        string[] prefixes = { "Nova", "Stella", "Terra", "Aqua", "Geo", "Aether", "Cosmo", "Pyro",
                              "Nexus", "Zenith", "Orbis", "Helix", "Cipher", "Vortex", "Echo", "Prism" };
        string[] suffixes = { "Prime", "Minor", "Major", "Alpha", "Beta", "Gamma", "Delta", "Omega",
                              "Nexus", "Core", "Edge", "Reach", "Haven", "Point", "Station", "Outpost" };

        string prefix = prefixes[rng.Next(prefixes.Length)];
        string suffix = suffixes[rng.Next(suffixes.Length)];
        int number = rng.Next(100, 999);

        return $"{prefix}-{number}-{suffix}";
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
    private int GetTotalPlanetCount()
    {
        return planetTypeCount[PlanetType.Aquatic] +
               planetTypeCount[PlanetType.Desert] +
               planetTypeCount[PlanetType.Rocky] +
               planetTypeCount[PlanetType.Forest];
    }

    public void DebugPrintUniverseInfo()
    {
        Debug.Log($"=== UNIVERSE INFO ===");
        Debug.Log($"Seed: {universeSeed}");
        Debug.Log($"Seed Hash: {seedHash}");
        Debug.Log($"Generated Chunks: {generatedPlanets.Count}");
        Debug.Log($"Total Planets: {GetTotalPlanetCount()}");
        PrintPlanetDistribution();
        Debug.Log($"=====================");
    }

    private void PrintPlanetDistribution()
    {
        int total = GetTotalPlanetCount();

        if (total == 0) return;

        Debug.Log($"=== PLANET DISTRIBUTION ({total} planets) ===");
        Debug.Log($"Aquatic: {planetTypeCount[PlanetType.Aquatic]} ({(float)planetTypeCount[PlanetType.Aquatic] / total * 100:F1}%)");
        Debug.Log($"Desert: {planetTypeCount[PlanetType.Desert]} ({(float)planetTypeCount[PlanetType.Desert] / total * 100:F1}%)");
        Debug.Log($"Rocky: {planetTypeCount[PlanetType.Rocky]} ({(float)planetTypeCount[PlanetType.Rocky] / total * 100:F1}%)");
        Debug.Log($"Forest: {planetTypeCount[PlanetType.Forest]} ({(float)planetTypeCount[PlanetType.Forest] / total * 100:F1}%)");
        Debug.Log($"=========================================");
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
    Small,
    Medium,
    Large
}
#endregion