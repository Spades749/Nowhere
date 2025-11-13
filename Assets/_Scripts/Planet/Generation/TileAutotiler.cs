using UnityEngine;
using UnityEngine.Tilemaps;

public class TileAutotiler
{
    private PlanetTilesetConfig tilesetConfig;
    private System.Random random;
    
    public TileAutotiler(PlanetTilesetConfig config, int seed)
    {
        tilesetConfig = config;
        random = new System.Random(seed);
    }
    
    public Tile GetTileForPosition(int x, int y, PlanetGenerator generator, TileCategory category)
    {
        if (tilesetConfig == null)
        {
            Debug.LogError("TilesetConfig is null!");
            return null;
        }
    
        var neighbors = TileNeighborhood.GetNeighbors(x, y, generator);
        TileShape shape = TileNeighborhood.DetermineShape(neighbors);
    
        // DEBUG : Log pour voir ce qui se passe
        if (x == 100 && y >= 200 && y <= 205) // Test sur quelques tiles
        {
            Debug.Log($"Tile ({x},{y}) - Up:{neighbors.hasUp} Down:{neighbors.hasDown} Left:{neighbors.hasLeft} Right:{neighbors.hasRight} → Shape:{shape}");
        }
    
        return GetTileByShapeAndCategory(shape, category);
    }
    
    private Tile GetTileByShapeAndCategory(TileShape shape, TileCategory category)
    {
        if (category == TileCategory.Surface)
        {
            Tile result = shape switch
            {
                TileShape.Full => tilesetConfig.unityTileSolid,
                TileShape.Floor => tilesetConfig.unityTileFloor,
                TileShape.Ceiling => tilesetConfig.unityTileCeiling,
                TileShape.WallLeft => tilesetConfig.unityTileWallLeft,
                TileShape.WallRight => tilesetConfig.unityTileWallRight,
                TileShape.CornerTopLeft => tilesetConfig.unityTileCornerTL,
                TileShape.CornerTopRight => tilesetConfig.unityTileCornerTR,
                TileShape.CornerBottomLeft => tilesetConfig.unityTileCornerBL,
                TileShape.CornerBottomRight => tilesetConfig.unityTileCornerBR,
                _ => tilesetConfig.unityTileSolid
            };
            
            if (result == null)
            {
                Debug.LogWarning($"Missing tile for shape: {shape}");
            }
        
            return result;
        }
    
        if (category == TileCategory.Underground)
        {
            return tilesetConfig.GetRandomDirtTile(random);
        }
    
        if (category == TileCategory.Stone)
        {
            return tilesetConfig.GetRandomStoneTile(random);
        }
    
        return tilesetConfig.unityTileSolid;
    }
    
    public void UpdateTilesetConfig(PlanetTilesetConfig newConfig)
    {
        tilesetConfig = newConfig;
    }
}

public enum TileCategory
{
    Surface,
    Underground,
    Stone,
    Ore
}