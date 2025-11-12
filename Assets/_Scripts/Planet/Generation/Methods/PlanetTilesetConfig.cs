using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "TilesetConfig", menuName = "Nowhere/Planet/Tileset Config")]
public class PlanetTilesetConfig : ScriptableObject
{
    [Header("Planet Info")]
    public PlanetType planetType;
    public string planetTypeName;
    
    [Header("Tile Sprites - Assign Manually")]
    [Tooltip("Le sprite du bloc plein central")]
    public Sprite solidCenter;
    
    [Tooltip("Les sprites des coins")]
    public Sprite cornerTopLeft;
    public Sprite cornerTopRight;
    public Sprite cornerBottomLeft;
    public Sprite cornerBottomRight;
    
    [Tooltip("Les sprites des murs")]
    public Sprite wallLeft;
    public Sprite wallRight;
    
    [Tooltip("Les sprites des bords horizontaux")]
    public Sprite ceiling;
    public Sprite floor;
    
    [Header("Underground Tiles")]
    [Tooltip("Tuiles pour le sous-sol (terre)")]
    public Sprite[] dirtTiles;
    
    [Tooltip("Tuiles pour la pierre profonde")]
    public Sprite[] stoneTiles;
    
    // Tiles Unity générées au runtime (NON sérialisées)
    [System.NonSerialized] public Tile unityTileSolid;
    [System.NonSerialized] public Tile unityTileCornerTL;
    [System.NonSerialized] public Tile unityTileCornerTR;
    [System.NonSerialized] public Tile unityTileCornerBL;
    [System.NonSerialized] public Tile unityTileCornerBR;
    [System.NonSerialized] public Tile unityTileWallLeft;
    [System.NonSerialized] public Tile unityTileWallRight;
    [System.NonSerialized] public Tile unityTileCeiling;
    [System.NonSerialized] public Tile unityTileFloor;
    [System.NonSerialized] public Tile[] unityTilesDirt;
    [System.NonSerialized] public Tile[] unityTilesStone;
    
    public void GenerateTiles()
    {
        Debug.Log($"Generating tiles for {planetTypeName}...");
        
        // Génère les tiles de surface
        unityTileSolid = CreateTileFromSprite(solidCenter);
        unityTileCornerTL = CreateTileFromSprite(cornerTopLeft);
        unityTileCornerTR = CreateTileFromSprite(cornerTopRight);
        unityTileCornerBL = CreateTileFromSprite(cornerBottomLeft);
        unityTileCornerBR = CreateTileFromSprite(cornerBottomRight);
        unityTileWallLeft = CreateTileFromSprite(wallLeft);
        unityTileWallRight = CreateTileFromSprite(wallRight);
        unityTileCeiling = CreateTileFromSprite(ceiling);
        unityTileFloor = CreateTileFromSprite(floor);
        
        // Génère les tiles de terre
        if (dirtTiles != null && dirtTiles.Length > 0)
        {
            unityTilesDirt = new Tile[dirtTiles.Length];
            for (int i = 0; i < dirtTiles.Length; i++)
            {
                unityTilesDirt[i] = CreateTileFromSprite(dirtTiles[i]);
            }
        }
        else
        {
            // Fallback : utilise le solid center
            unityTilesDirt = new Tile[] { unityTileSolid };
        }
        
        // Génère les tiles de pierre
        if (stoneTiles != null && stoneTiles.Length > 0)
        {
            unityTilesStone = new Tile[stoneTiles.Length];
            for (int i = 0; i < stoneTiles.Length; i++)
            {
                unityTilesStone[i] = CreateTileFromSprite(stoneTiles[i]);
            }
        }
        else
        {
            // Fallback : utilise le solid center
            unityTilesStone = new Tile[] { unityTileSolid };
        }
        
        Debug.Log($"Tiles generated successfully for {planetTypeName}!");
    }
    
    private Tile CreateTileFromSprite(Sprite sprite)
    {
        if (sprite == null)
        {
            Debug.LogWarning($"Sprite is null for {planetTypeName}! Using fallback.");
            return CreateFallbackTile();
        }
        
        Tile tile = ScriptableObject.CreateInstance<Tile>();
        tile.sprite = sprite;
        tile.colliderType = Tile.ColliderType.Grid;
        return tile;
    }
    
    private Tile CreateFallbackTile()
    {
        Tile tile = ScriptableObject.CreateInstance<Tile>();
        tile.color = Color.magenta; // Rose vif pour voir les erreurs
        return tile;
    }
    
    public Tile GetRandomDirtTile(System.Random random)
    {
        if (unityTilesDirt == null || unityTilesDirt.Length == 0)
        {
            Debug.LogWarning($"No dirt tiles for {planetTypeName}!");
            return unityTileSolid;
        }
        
        return unityTilesDirt[random.Next(unityTilesDirt.Length)];
    }
    
    public Tile GetRandomStoneTile(System.Random random)
    {
        if (unityTilesStone == null || unityTilesStone.Length == 0)
        {
            Debug.LogWarning($"No stone tiles for {planetTypeName}!");
            return unityTileSolid;
        }
        
        return unityTilesStone[random.Next(unityTilesStone.Length)];
    }
}