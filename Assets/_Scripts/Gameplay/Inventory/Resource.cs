using UnityEngine;

[CreateAssetMenu(menuName = "Nowhere/Items/Resource")]
public class Resource : ScriptableObject
{
    [Header("Resource Info")]
    public string resourceId;
    public string resourceName;
    public string description;

    [Header("Visual")]
    public Sprite icon;
    public Color resourceColor = Color.white;

    [Header("Properties")]
    public int baseValue = 1;
    public ResourceRarity rarity = ResourceRarity.Common;
    public bool isStackable = true;
    public int maxStackSize = 99;
}

public enum ResourceRarity
{
    Common,
    Uncommon,
    Rare,
    Epic,
    Legendary
}