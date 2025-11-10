using UnityEngine;

public class TerrainModifier : MonoBehaviour
{
    public static TerrainModifier Instance { get; private set; }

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

    public void ModifyTerrain(Vector2 worldPosition, int radius, bool destroy)
    {
        if (PlanetGenerator.Instance == null)
            return;

        Vector2Int gridPos = PlanetGenerator.Instance.WorldToGridPosition(worldPosition);

        for (int dx = -radius; dx <= radius; dx++)
        {
            for (int dy = -radius; dy <= radius; dy++)
            {
                if (dx * dx + dy * dy <= radius * radius)
                {
                    int x = gridPos.x + dx;
                    int y = gridPos.y + dy;

                    if (PlanetGenerator.Instance.IsValidCoordinate(x, y))
                    {
                        if (destroy)
                        {
                            PlanetGenerator.Instance.AddTileToGrid(x, y, TileType.Air);
                        }
                        else
                        {
                            PlanetGenerator.Instance.AddTileToGrid(x, y, TileType.Stone);
                        }
                    }
                }
            }
        }
    }

    public void MineTile(Vector2 worldPosition)
    {
        if (PlanetGenerator.Instance == null)
            return;

        Vector2Int gridPos = PlanetGenerator.Instance.WorldToGridPosition(worldPosition);

        if (PlanetGenerator.Instance.IsValidCoordinate(gridPos.x, gridPos.y))
        {
            TileType tileType = PlanetGenerator.Instance.GetTileAt(gridPos.x, gridPos.y);

            if (tileType != TileType.Air)
            {
                PlanetGenerator.Instance.AddTileToGrid(gridPos.x, gridPos.y, TileType.Air);

                string resourceId = GetResourceFromTile(tileType);
                if (InventorySystem.Instance != null && !string.IsNullOrEmpty(resourceId))
                {
                    InventorySystem.Instance.AddItem(resourceId, 1);
                }

                Debug.Log($"Mined {tileType} at {gridPos}");
            }
        }
    }

    private string GetResourceFromTile(TileType tileType)
    {
        return tileType switch
        {
            TileType.Stone => "Stone",
            TileType.IronOre => "Iron Ore",
            TileType.GoldOre => "Gold Ore",
            TileType.Coal => "Coal",
            TileType.Dirt => "Dirt",
            TileType.Sand => "Sand",
            _ => null
        };
    }
}