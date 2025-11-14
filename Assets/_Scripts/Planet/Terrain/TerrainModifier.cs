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
}