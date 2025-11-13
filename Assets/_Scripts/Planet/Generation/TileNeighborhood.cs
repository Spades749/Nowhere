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
        // LOGIQUE SIMPLE ET CLAIRE
        
        // === CAS 1 : BLOC PLEIN (tous les 4 côtés) ===
        if (n.hasUp && n.hasDown && n.hasLeft && n.hasRight)
            return TileShape.Full;
        
        // === CAS 2 : SOL (rien en haut, mais les 3 autres côtés présents) ===
        if (!n.hasUp && n.hasDown && n.hasLeft && n.hasRight)
            return TileShape.Floor;
        
        // === CAS 3 : PLAFOND (rien en bas, mais les 3 autres côtés présents) ===
        if (n.hasUp && !n.hasDown && n.hasLeft && n.hasRight)
            return TileShape.Ceiling;
        
        // === CAS 4 : MUR GAUCHE (rien à gauche, mais les 3 autres côtés présents) ===
        if (n.hasUp && n.hasDown && !n.hasLeft && n.hasRight)
            return TileShape.WallLeft;
        
        // === CAS 5 : MUR DROIT (rien à droite, mais les 3 autres côtés présents) ===
        if (n.hasUp && n.hasDown && n.hasLeft && !n.hasRight)
            return TileShape.WallRight;
        
        // === CAS 6 : COIN HAUT-GAUCHE (gauche + bas, pas haut ni droite) ===
        if (!n.hasUp && n.hasDown && n.hasLeft && !n.hasRight)
            return TileShape.CornerTopRight;
        
        // === CAS 7 : COIN HAUT-DROIT (droite + bas, pas haut ni gauche) ===
        if (!n.hasUp && n.hasDown && !n.hasLeft && n.hasRight)
            return TileShape.CornerTopLeft;
        
        // === CAS 8 : COIN BAS-GAUCHE (gauche + haut, pas bas ni droite) ===
        if (n.hasUp && !n.hasDown && n.hasLeft && !n.hasRight)
            return TileShape.CornerBottomRight;
        
        // === CAS 9 : COIN BAS-DROIT (droite + haut, pas bas ni gauche) ===
        if (n.hasUp && !n.hasDown && !n.hasLeft && n.hasRight)
            return TileShape.CornerBottomLeft;
        
        // === CAS 10 : SOL avec un côté manquant ===
        // Sol sans mur gauche
        if (!n.hasUp && n.hasDown && !n.hasLeft && n.hasRight)
            return TileShape.CornerTopLeft;
        
        // Sol sans mur droit
        if (!n.hasUp && n.hasDown && n.hasLeft && !n.hasRight)
            return TileShape.CornerTopRight;
        
        // === CAS 11 : PLAFOND avec un côté manquant ===
        // Plafond sans mur gauche
        if (n.hasUp && !n.hasDown && !n.hasLeft && n.hasRight)
            return TileShape.CornerBottomLeft;
        
        // Plafond sans mur droit
        if (n.hasUp && !n.hasDown && n.hasLeft && !n.hasRight)
            return TileShape.CornerBottomRight;
        
        // === CAS 12 : Seulement le bas (colonne solo du haut) ===
        if (!n.hasUp && n.hasDown && !n.hasLeft && !n.hasRight)
            return TileShape.Floor;
        
        // === CAS 13 : Seulement le haut (colonne solo du bas) ===
        if (n.hasUp && !n.hasDown && !n.hasLeft && !n.hasRight)
            return TileShape.Ceiling;
        
        // === CAS 14 : Seulement la droite (ligne solo gauche) ===
        if (!n.hasUp && !n.hasDown && !n.hasLeft && n.hasRight)
            return TileShape.WallLeft;
        
        // === CAS 15 : Seulement la gauche (ligne solo droite) ===
        if (!n.hasUp && !n.hasDown && n.hasLeft && !n.hasRight)
            return TileShape.WallRight;
        
        // === CAS 16 : Haut et bas seulement (colonne verticale) ===
        if (n.hasUp && n.hasDown && !n.hasLeft && !n.hasRight)
            return TileShape.Full;
        
        // === CAS 17 : Gauche et droite seulement (ligne horizontale) ===
        if (!n.hasUp && !n.hasDown && n.hasLeft && n.hasRight)
            return TileShape.Full;
        
        // === CAS 18 : Aucun voisin (bloc isolé) ===
        if (!n.hasUp && !n.hasDown && !n.hasLeft && !n.hasRight)
            return TileShape.Full;
        
        // === FALLBACK (ne devrait jamais arriver) ===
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