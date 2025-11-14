using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;

public class MobSpawner : MonoBehaviour
{
    public static MobSpawner Instance { get; private set; }
    
    #region Configuration
    [Header("Mob Configuration")]
    [SerializeField] private MobConfig mobConfig;
    
    [Header("Prefab")]
    [SerializeField] private GameObject mobPrefab;
    
    [Header("Spawn Settings")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float spawnHeightOffset = 1f;
    [SerializeField] private float minDistanceBetweenMobs = 3f;
    #endregion
    
    #region State
    private List<GameObject> spawnedMobs = new List<GameObject>();
    private PlanetGenerator planetGenerator;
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
    
    public async UniTask SpawnMobsForPlanet(PlanetType planetType, int seed, CancellationToken cancellationToken)
    {
        planetGenerator = PlanetGenerator.Instance;
        
        if (planetGenerator == null)
        {
            Debug.LogError("PlanetGenerator instance not found!");
            return;
        }
        
        if (mobConfig == null)
        {
            Debug.LogError("MobConfig not assigned!");
            return;
        }
        
        if (mobPrefab == null)
        {
            Debug.LogError("Mob prefab not assigned!");
            return;
        }
        
        // Clear previous mobs
        ClearAllMobs();
        
        // Get mob data for this planet type
        MobConfig.PlanetMobData mobData = mobConfig.GetMobDataForPlanet(planetType);
        if (mobData == null)
        {
            Debug.LogWarning($"No mob data for planet type: {planetType}");
            return;
        }
        
        // Determine number of mobs to spawn
        System.Random random = new System.Random(seed);
        int mobCount = random.Next(mobConfig.minMobsPerPlanet, mobConfig.maxMobsPerPlanet + 1);
        
        Debug.Log($"Spawning {mobCount} {mobData.mobName}(s) on {planetType} planet");
        
        // Wait for chunk system to be ready
        await UniTask.Delay(500, cancellationToken: cancellationToken);
        
        // Spawn mobs
        List<Vector2> spawnPositions = GenerateSpawnPositions(mobCount, random);
        
        foreach (Vector2 spawnPos in spawnPositions)
        {
            cancellationToken.ThrowIfCancellationRequested();
            
            GameObject mob = SpawnMob(spawnPos, mobData);
            if (mob != null)
            {
                spawnedMobs.Add(mob);
            }
            
            await UniTask.Yield();
        }
        
        Debug.Log($"Successfully spawned {spawnedMobs.Count} mobs");
    }
    
    private List<Vector2> GenerateSpawnPositions(int count, System.Random random)
    {
        List<Vector2> positions = new List<Vector2>();
        int attempts = 0;
        int maxAttempts = mobConfig.spawnAttempts;
        
        int planetWidth = planetGenerator.Grid.Width;
        int planetHeight = planetGenerator.Grid.Height;
        
        int minY = Mathf.FloorToInt(planetHeight * mobConfig.minSpawnHeight);
        int maxY = Mathf.FloorToInt(planetHeight * mobConfig.maxSpawnHeight);
        
        while (positions.Count < count && attempts < maxAttempts)
        {
            attempts++;
            
            // Random X position
            int x = random.Next(10, planetWidth - 10);
            
            // Find surface at this X
            Vector2? surfacePos = FindSurfacePosition(x, minY, maxY);
            
            if (surfacePos.HasValue)
            {
                // Check distance from other mobs
                bool tooClose = false;
                foreach (Vector2 existingPos in positions)
                {
                    if (Vector2.Distance(existingPos, surfacePos.Value) < minDistanceBetweenMobs)
                    {
                        tooClose = true;
                        break;
                    }
                }
                
                if (!tooClose)
                {
                    positions.Add(surfacePos.Value);
                }
            }
        }
        
        return positions;
    }
    
    private Vector2? FindSurfacePosition(int x, int minY, int maxY)
    {
        // Search from top to bottom for first solid tile
        for (int y = maxY; y >= minY; y--)
        {
            TileType currentTile = planetGenerator.GetTileAt(x, y);
            TileType aboveTile = planetGenerator.GetTileAt(x, y + 1);
            
            // Found solid ground with air above
            if (IsSolidTile(currentTile) && aboveTile == TileType.Air)
            {
                Vector2 worldPos = planetGenerator.GridToWorldPosition(x, y);
                worldPos.y += spawnHeightOffset;
                return worldPos;
            }
        }
        
        return null;
    }
    
    private bool IsSolidTile(TileType tileType)
    {
        return tileType != TileType.Air && 
               tileType != TileType.Water && 
               tileType != TileType.Lava;
    }
    
    private GameObject SpawnMob(Vector2 position, MobConfig.PlanetMobData mobData)
    {
        GameObject mobObject = Instantiate(mobPrefab, position, Quaternion.identity, transform);
        mobObject.name = $"{mobData.mobName}_{spawnedMobs.Count}";
        
        // Initialize mob component
        PlanetMob mob = mobObject.GetComponent<PlanetMob>();
        if (mob != null)
        {
            mob.Initialize(mobData, mobConfig);
        }
        else
        {
            Debug.LogError("PlanetMob component not found on prefab!");
            Destroy(mobObject);
            return null;
        }
        
        // Add Enemy component for quest system
        Enemy enemy = mobObject.GetComponent<Enemy>();
        if (enemy == null)
        {
            enemy = mobObject.AddComponent<Enemy>();
        }
        
        return mobObject;
    }
    
    public void ClearAllMobs()
    {
        foreach (GameObject mob in spawnedMobs)
        {
            if (mob != null)
            {
                Destroy(mob);
            }
        }
        
        spawnedMobs.Clear();
        Debug.Log("All mobs cleared");
    }
    
    private void OnDestroy()
    {
        ClearAllMobs();
    }
}
