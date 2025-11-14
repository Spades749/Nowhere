using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "DecorationGenerator", menuName = "Nowhere/Planet Generation/Decoration Generator")]
public class DecorationGenerator : ScriptableObject
{
    [System.Serializable]
    public class DecorationLayer
    {
        [Header("Settings")]
        public string layerName = "Trees";
        public bool enabled = true;
        
        [Header("Spawn Settings")]
        [Range(0f, 1f)] public float spawnChance = 0.15f;
        public int minSpacing = 3;
        public int maxSpacing = 8;
        
        [Header("Height Restrictions")]
        public bool useHeightRestriction = false;
        public int minHeight = 0;
        public int maxHeight = 999;
        
        [Header("Sprites")]
        public Sprite[] decorationSprites;
        
        [Header("Placement Rules")]
        public TileType[] validGroundTypes = new TileType[] { TileType.Grass };
        public bool requiresAirAbove = true;
    }
    
    [Header("Decoration Layers")]
    [SerializeField] private List<DecorationLayer> decorationLayers = new List<DecorationLayer>();
    
    [Header("Generation Settings")]
    [SerializeField] private int stepDelay = 5;
    
    [Header("Debug")]
    [SerializeField] private bool debugMode = false;
    
    public async UniTask Generate(PlanetGenerator generator, int seed, CancellationToken ct)
    {
        Debug.Log("=== Generating Decorations ===");
        
        System.Random random = new System.Random(seed + 5000);
        
        // Pour chaque layer de décoration
        foreach (var layer in decorationLayers)
        {
            if (!layer.enabled)
            {
                Debug.Log($"  - Skipping layer: {layer.layerName} (disabled)");
                continue;
            }
            
            if (layer.decorationSprites == null || layer.decorationSprites.Length == 0)
            {
                Debug.LogWarning($"  - Skipping layer: {layer.layerName} (no sprites assigned)");
                continue;
            }
            
            Debug.Log($"  - Generating layer: {layer.layerName}");
            await GenerateLayer(generator, layer, random, ct);
        }
        
        Debug.Log("=== Decorations Complete! ===");
    }
    
    private async UniTask GenerateLayer(PlanetGenerator generator, DecorationLayer layer, System.Random random, CancellationToken ct)
    {
        int nextSpawn = random.Next(layer.minSpacing, layer.maxSpacing + 1);
        int decorationsPlaced = 0;
        
        // CORRECTION : Limite à la largeur réelle de la map
        int maxX = Mathf.Min(generator.Grid.Width - 1, generator.Grid.Width);
        
        for (int x = 0; x < maxX; x++)
        {
            ct.ThrowIfCancellationRequested();
            
            // Attend avant le prochain spawn potentiel
            if (x < nextSpawn)
                continue;
            
            // Trouve la surface à cette position
            int surfaceY = FindSurface(generator, x, layer);
            
            if (surfaceY == -1)
                continue;
            
            // CORRECTION : Vérifie qu'on est dans les limites de hauteur
            if (surfaceY + 1 >= generator.Grid.Height)
                continue;
            
            // Vérifie les restrictions de hauteur
            if (layer.useHeightRestriction)
            {
                if (surfaceY < layer.minHeight || surfaceY > layer.maxHeight)
                    continue;
            }
            
            // Vérifie s'il y a de l'air au-dessus
            if (layer.requiresAirAbove)
            {
                TileType above = generator.GetTileAt(x, surfaceY + 1);
                if (above != TileType.Air)
                    continue;
            }
            
            // Chance de spawn
            if (random.NextDouble() < layer.spawnChance)
            {
                Sprite sprite = layer.decorationSprites[random.Next(layer.decorationSprites.Length)];
                
                // CORRECTION : Place à surfaceY + 1 (juste au-dessus du sol)
                PlaceDecoration(generator, x, surfaceY + 1, sprite, layer.layerName);
                decorationsPlaced++;
                
                nextSpawn = x + random.Next(layer.minSpacing, layer.maxSpacing + 1);
            }
            
            if (x % 64 == 0)
            {
                await UniTask.Delay(stepDelay, cancellationToken: ct);
            }
        }
        
        Debug.Log($"  - Layer '{layer.layerName}' complete: {decorationsPlaced} decorations placed");
    }
    
    private int FindSurface(PlanetGenerator generator, int x, DecorationLayer layer)
    {
        // Cherche du haut vers le bas
        for (int y = generator.Grid.Height - 1; y >= 0; y--)
        {
            TileType tile = generator.GetTileAt(x, y);
            
            // DEBUG optionnel
            if (debugMode && x % 100 == 0 && tile != TileType.Air)
            {
                Debug.Log($"Column {x}, Y={y}: TileType.{tile}");
            }
            
            // Vérifie si c'est un type de sol valide
            foreach (var validType in layer.validGroundTypes)
            {
                if (tile == validType)
                {
                    return y;
                }
            }
        }
        
        return -1;
    }
    
    private void PlaceDecoration(PlanetGenerator generator, int x, int y, Sprite sprite, string layerName)
    {
        GameObject decorationObj = new GameObject($"{layerName}_{x}_{y}");

        Vector2 worldPos = generator.GridToWorldPosition(x, y);

        decorationObj.transform.position = new Vector3(worldPos.x, worldPos.y, 0);
        decorationObj.transform.SetParent(generator.transform);

        SpriteRenderer renderer = decorationObj.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingLayerName = "Decoration";
        renderer.sortingOrder = 0;
       
        if (debugMode)
        {
            Debug.Log($"Decoration placed: Grid({x},{y}) → World({worldPos.x:F1}, {worldPos.y:F1})");
        }
    }
}