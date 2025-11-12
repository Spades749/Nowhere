using UnityEngine;

public static class TileNeighborhood
{
    public struct NeighborInfo
    {
        public bool hasUp;
        public bool hasDown;
        public bool hasLeft;
        public bool hasRight;
        public bool hasUpLeft;
        public bool hasUpRight;
        public bool hasDownLeft;
        public bool hasDownRight;
    }
    
    public static NeighborInfo GetNeighbors(int x, int y, PlanetGenerator generator)
    {
        NeighborInfo info = new NeighborInfo();
        
        info.hasUp = IsSolid(x, y + 1, generator);
        info.hasDown = IsSolid(x, y - 1, generator);
        info.hasLeft = IsSolid(x - 1, y, generator);
        info.hasRight = IsSolid(x + 1, y, generator);
        
        info.hasUpLeft = IsSolid(x - 1, y + 1, generator);
        info.hasUpRight = IsSolid(x + 1, y + 1, generator);
        info.hasDownLeft = IsSolid(x - 1, y - 1, generator);
        info.hasDownRight = IsSolid(x + 1, y - 1, generator);
        
        return info;
    }
    
    private static bool IsSolid(int x, int y, PlanetGenerator generator)
    {
        if (!generator.IsValidCoordinate(x, y))
            return false;
        
        TileType tile = generator.GetTileAt(x, y);
        return IsSolidTileType(tile);
    }
    
    public static bool IsSolidTileType(TileType tileType)
    {
        return tileType != TileType.Air && tileType != TileType.Water;
    }
    
    public static TileShape DetermineShape(NeighborInfo n)
    {
        // === PRIORITE 1 : COINS EXTERIEURS (angles sortants) ===
        // Coin haut-gauche : rien en haut, rien à gauche
        if (!n.hasUp && !n.hasLeft && n.hasDown && n.hasRight)
            return TileShape.CornerTopLeft;
        
        // Coin haut-droit : rien en haut, rien à droite
        if (!n.hasUp && !n.hasRight && n.hasDown && n.hasLeft)
            return TileShape.CornerTopRight;
        
        // Coin bas-gauche : rien en bas, rien à gauche
        if (!n.hasDown && !n.hasLeft && n.hasUp && n.hasRight)
            return TileShape.CornerBottomLeft;
        
        // Coin bas-droit : rien en bas, rien à droite
        if (!n.hasDown && !n.hasRight && n.hasUp && n.hasLeft)
            return TileShape.CornerBottomRight;
        
        // === PRIORITE 2 : BORDS SIMPLES ===
        // Mur gauche : vide à gauche seulement
        if (!n.hasLeft && n.hasUp && n.hasDown && n.hasRight)
            return TileShape.WallLeft;
        
        // Mur droit : vide à droite seulement
        if (!n.hasRight && n.hasUp && n.hasDown && n.hasLeft)
            return TileShape.WallRight;
        
        // Sol : vide en haut seulement
        if (!n.hasUp && n.hasDown && n.hasLeft && n.hasRight)
            return TileShape.Floor;
        
        // Plafond : vide en bas seulement
        if (!n.hasDown && n.hasUp && n.hasLeft && n.hasRight)
            return TileShape.Ceiling;
        
        // === PRIORITE 3 : CAS AVEC 2 COTES VIDES (mais pas adjacents) ===
        // Sol + Mur gauche
        if (!n.hasUp && !n.hasLeft && n.hasDown && n.hasRight)
            return TileShape.CornerTopLeft;
        
        // Sol + Mur droit
        if (!n.hasUp && !n.hasRight && n.hasDown && n.hasLeft)
            return TileShape.CornerTopRight;
        
        // Plafond + Mur gauche
        if (!n.hasDown && !n.hasLeft && n.hasUp && n.hasRight)
            return TileShape.CornerBottomLeft;
        
        // Plafond + Mur droit
        if (!n.hasDown && !n.hasRight && n.hasUp && n.hasLeft)
            return TileShape.CornerBottomRight;
        
        // Murs gauche + droit (colonne)
        if (!n.hasLeft && !n.hasRight && n.hasUp && n.hasDown)
            return TileShape.Full;
        
        // Sol + Plafond (rare mais possible)
        if (!n.hasUp && !n.hasDown && n.hasLeft && n.hasRight)
            return TileShape.Full;
        
        // === PRIORITE 4 : CAS AVEC 3 COTES VIDES ===
        if (!n.hasUp && !n.hasLeft && !n.hasRight && n.hasDown)
            return TileShape.Floor;
        
        if (!n.hasDown && !n.hasLeft && !n.hasRight && n.hasUp)
            return TileShape.Ceiling;
        
        if (!n.hasUp && !n.hasDown && !n.hasLeft && n.hasRight)
            return TileShape.WallLeft;
        
        if (!n.hasUp && !n.hasDown && !n.hasRight && n.hasLeft)
            return TileShape.WallRight;
        
        // === PRIORITE 5 : BLOC PLEIN (entouré) ===
        if (n.hasUp && n.hasDown && n.hasLeft && n.hasRight)
            return TileShape.Full;
        
        // === PRIORITE 6 : ISOLE (aucun voisin) ===
        if (!n.hasUp && !n.hasDown && !n.hasLeft && !n.hasRight)
            return TileShape.Full;
        
        // === FALLBACK ===
        return TileShape.Full;
    }
}

public enum TileShape
{
    Full,
    Floor,
    Ceiling,
    WallLeft,
    WallRight,
    CornerTopLeft,
    CornerTopRight,
    CornerBottomLeft,
    CornerBottomRight
}