using UnityEngine;
using System.Collections.Generic;

public class ShipUpgradeSystem : MonoBehaviour
{
    public static ShipUpgradeSystem Instance { get; private set; }

    [Header("Upgrade Costs")]
    [SerializeField] private int speedUpgradeCost = 100;
    [SerializeField] private int storageUpgradeCost = 150;
    [SerializeField] private int scannerUpgradeCost = 200;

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

    public bool CanUpgradeSpeed()
    {
        // TODO: Check if player has enough currency
        return true;
    }

    public bool CanUpgradeStorage()
    {
        return true;
    }

    public bool CanUpgradeScanner()
    {
        return true;
    }

    public void UpgradeSpeed()
    {
        if (!CanUpgradeSpeed())
        {
            Debug.LogWarning("Cannot upgrade speed!");
            return;
        }

        // TODO: Deduct cost
        if (ShipStats.Instance != null)
        {
            ShipStats.Instance.UpgradeSpeed();
        }
    }

    public void UpgradeStorage()
    {
        if (!CanUpgradeStorage())
        {
            Debug.LogWarning("Cannot upgrade storage!");
            return;
        }

        if (ShipStats.Instance != null)
        {
            ShipStats.Instance.UpgradeStorage();
        }
    }

    public void UpgradeScanner()
    {
        if (!CanUpgradeScanner())
        {
            Debug.LogWarning("Cannot upgrade scanner!");
            return;
        }

        if (ShipStats.Instance != null)
        {
            ShipStats.Instance.UpgradeScanner();
        }
    }

    public int GetSpeedUpgradeCost()
    {
        return speedUpgradeCost;
    }

    public int GetStorageUpgradeCost()
    {
        return storageUpgradeCost;
    }

    public int GetScannerUpgradeCost()
    {
        return scannerUpgradeCost;
    }
}