using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class InventoryUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private Transform itemContainer;
    [SerializeField] private GameObject itemSlotPrefab;

    private List<GameObject> itemSlots = new List<GameObject>();
    private bool isOpen = false;

    private void Start()
    {
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
        }

        if (InventorySystem.Instance != null)
        {
            InventorySystem.Instance.OnInventoryChanged += RefreshInventory;
        }
    }

    private void OnDestroy()
    {
        if (InventorySystem.Instance != null)
        {
            InventorySystem.Instance.OnInventoryChanged -= RefreshInventory;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            ToggleInventory();
        }
    }

    public void ToggleInventory()
    {
        isOpen = !isOpen;

        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(isOpen);
        }

        if (isOpen)
        {
            RefreshInventory();
        }
    }

    private void RefreshInventory()
    {
        if (!isOpen || itemContainer == null)
            return;

        foreach (var slot in itemSlots)
        {
            Destroy(slot);
        }
        itemSlots.Clear();

        if (InventorySystem.Instance != null)
        {
            foreach (var item in InventorySystem.Instance.Items.Values)
            {
                CreateItemSlot(item);
            }
        }
    }

    private void CreateItemSlot(InventoryItem item)
    {
        if (itemSlotPrefab == null || itemContainer == null)
            return;

        GameObject slot = Instantiate(itemSlotPrefab, itemContainer);
        itemSlots.Add(slot);

        TextMeshProUGUI itemText = slot.GetComponentInChildren<TextMeshProUGUI>();
        if (itemText != null)
        {
            itemText.text = $"{item.itemId} x{item.quantity}";
        }

        // TODO: Set icon, add click handler, etc.
    }
}