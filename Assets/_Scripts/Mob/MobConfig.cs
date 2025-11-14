using UnityEngine;

[CreateAssetMenu(fileName = "MobConfig", menuName = "Nowhere/Mob Configuration")]
public class MobConfig : ScriptableObject
{
    [System.Serializable]
    public class PlanetMobData
    {
        [Header("Mob Type")]
        public PlanetType planetType;
        public string mobName;
        
        [Header("Sprites & Animations")]
        public Sprite[] runSprites;
        public Sprite[] dieSprites;
        public float animationSpeed = 0.1f;
        
        [Header("Stats")]
        public int health = 1;
        public float moveSpeed = 2f;
        public float patrolDistance = 5f;
    }
    
    [Header("Mob Configurations per Planet")]
    public PlanetMobData[] mobConfigs;
    
    [Header("Spawn Settings")]
    public int minMobsPerPlanet = 15;
    public int maxMobsPerPlanet = 25;
    public float minSpawnHeight = 0.3f;
    public float maxSpawnHeight = 0.8f;
    public int spawnAttempts = 100;
    
    [Header("Physics")]
    public float knockbackForce = 5f;
    public float bounceForce = 10f;
    
    public PlanetMobData GetMobDataForPlanet(PlanetType planetType)
    {
        foreach (var config in mobConfigs)
        {
            if (config.planetType == planetType)
            {
                return config;
            }
        }
        
        Debug.LogWarning($"No mob config found for planet type: {planetType}");
        return null;
    }
}
