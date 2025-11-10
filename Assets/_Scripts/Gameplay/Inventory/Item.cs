using UnityEngine;

[System.Serializable]
public class Item
{
    public string itemId;
    public string itemName;
    public string description;
    public ItemType itemType;
    public Sprite icon;
    public int maxStackSize = 99;
    public bool isStackable = true;
}

public enum ItemType
{
    Resource,
    Tool,
    Weapon,
    Consumable,
    QuestItem,
    Upgrade
}