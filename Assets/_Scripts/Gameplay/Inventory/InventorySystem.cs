using UnityEngine;
using System.Collections.Generic;
using System;

public class InventorySystem : MonoBehaviour
{
    public static InventorySystem Instance { get; private set; }

    #region Inventory Data
    [Header("Inventory")]
    [SerializeField] private int maxSlots = 40;
    private Dictionary<string, InventoryItem> items = new Dictionary<string, InventoryItem>();

    public int MaxSlots => maxSlots;
    public Dictionary<string, InventoryItem> Items => items;
    #endregion

    #region Events
    public event Action<string, int> OnItemAdded;
    public event Action<string, int> OnItemRemoved;
    public event Action OnInventoryChanged;
    #endregion

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    #region Add/Remove Items
    public bool AddItem(string itemId, int quantity = 1)
    {
        // Check capacity
        if (GetTotalItemCount() + quantity > maxSlots)
        {
            Debug.LogWarning("Inventory is full!");
            return false;
        }

        // Add to existing stack or create new
        if (items.ContainsKey(itemId))
        {
            items[itemId].quantity += quantity;
        }
        else
        {
            items[itemId] = new InventoryItem
            {
                itemId = itemId,
                quantity = quantity
            };
        }

        OnItemAdded?.Invoke(itemId, quantity);
        OnInventoryChanged?.Invoke();

        // Trigger quest progress
        QuestManager.Instance?.OnResourceMined(itemId);

        Debug.Log($"Added {quantity}x {itemId} to inventory");
        return true;
    }

    public bool RemoveItem(string itemId, int quantity = 1)
    {
        if (!items.ContainsKey(itemId))
        {
            Debug.LogWarning($"Item {itemId} not found in inventory!");
            return false;
        }

        if (items[itemId].quantity < quantity)
        {
            Debug.LogWarning($"Not enough {itemId} in inventory!");
            return false;
        }

        items[itemId].quantity -= quantity;

        if (items[itemId].quantity <= 0)
        {
            items.Remove(itemId);
        }

        OnItemRemoved?.Invoke(itemId, quantity);
        OnInventoryChanged?.Invoke();

        Debug.Log($"Removed {quantity}x {itemId} from inventory");
        return true;
    }

    public bool HasItem(string itemId, int quantity = 1)
    {
        return items.ContainsKey(itemId) && items[itemId].quantity >= quantity;
    }

    public int GetItemCount(string itemId)
    {
        return items.ContainsKey(itemId) ? items[itemId].quantity : 0;
    }

    public int GetTotalItemCount()
    {
        int total = 0;
        foreach (var item in items.Values)
        {
            total += item.quantity;
        }
        return total;
    }
    #endregion

    #region Crafting
    public bool CanCraft(CraftingRecipe recipe)
    {
        foreach (var ingredient in recipe.requiredItems)
        {
            if (!HasItem(ingredient.Key, ingredient.Value))
            {
                return false;
            }
        }
        return true;
    }

    public bool CraftItem(CraftingRecipe recipe)
    {
        if (!CanCraft(recipe))
        {
            Debug.LogWarning("Cannot craft: missing ingredients!");
            return false;
        }

        // Remove ingredients
        foreach (var ingredient in recipe.requiredItems)
        {
            RemoveItem(ingredient.Key, ingredient.Value);
        }

        // Add result
        AddItem(recipe.resultItemId, recipe.resultQuantity);

        Debug.Log($"Crafted {recipe.resultQuantity}x {recipe.resultItemId}");
        return true;
    }
    #endregion

    #region Save/Load
    public InventoryData GetSaveData()
    {
        InventoryData data = new InventoryData
        {
            items = new List<ItemData>()
        };

        foreach (var item in items.Values)
        {
            data.items.Add(new ItemData
            {
                itemId = item.itemId,
                quantity = item.quantity
            });
        }

        return data;
    }

    public void LoadInventory(InventoryData data)
    {
        items.Clear();

        foreach (var itemData in data.items)
        {
            items[itemData.itemId] = new InventoryItem
            {
                itemId = itemData.itemId,
                quantity = itemData.quantity
            };
        }

        OnInventoryChanged?.Invoke();
        Debug.Log($"Loaded {items.Count} items into inventory");
    }
    #endregion

    #region Utilities
    public void ClearInventory()
    {
        items.Clear();
        OnInventoryChanged?.Invoke();
        Debug.Log("Inventory cleared");
    }

    public void ExpandInventory(int additionalSlots)
    {
        maxSlots += additionalSlots;
        Debug.Log($"Inventory expanded to {maxSlots} slots");
    }
    #endregion
}

#region Data Structures
[System.Serializable]
public class InventoryItem
{
    public string itemId;
    public int quantity;
}

[System.Serializable]
public class CraftingRecipe
{
    public string recipeId;
    public string resultItemId;
    public int resultQuantity = 1;
    public Dictionary<string, int> requiredItems; // itemId -> quantity
}
#endregion