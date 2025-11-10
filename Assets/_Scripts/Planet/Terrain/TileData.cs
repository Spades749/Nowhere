using UnityEngine;

[CreateAssetMenu(menuName = "Nowhere/Terrain/Tile Data")]
public class TileData : ScriptableObject
{
    [Header("Tile Info")]
    public TileType tileType;
    public string tileName;

    [Header("Visual")]
    public Sprite sprite;
    public Color color = Color.white;

    [Header("Properties")]
    public bool isSolid = true;
    public bool isMineable = true;
    public int hardness = 1;

    [Header("Drops")]
    public string dropsResourceId;
    public int dropAmount = 1;
}