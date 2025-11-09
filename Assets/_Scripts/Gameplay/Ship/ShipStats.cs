using UnityEngine;
using System;

public class ShipStats : MonoBehaviour
{
    public static ShipStats Instance { get; private set; }

    #region Ship Stats
    [Header("Ship Stats")]
    [SerializeField] private int speedLevel = 1;
    [SerializeField] private int storageLevel = 1;
    [SerializeField] private int scannerLevel = 1;

    public int SpeedLevel => speedLevel;
    public int StorageLevel => storageLevel;
    public int ScannerLevel => scannerLevel;
    #endregion

    #region Calculated Stats
    [Header("Base Stats")]
    [SerializeField] private float baseSpeed = 5f;
    [SerializeField] private float speedPerLevel = 1f;

    [SerializeField] private int baseStorage = 20;
    [SerializeField] private int storagePerLevel = 10;

    [SerializeField] private float baseScanRange = 100f;
    [SerializeField] private float scanRangePerLevel = 50f;

    public float CurrentSpeed => baseSpeed + (speedLevel - 1) * speedPerLevel;
    public int CurrentStorage => baseStorage + (storageLevel - 1) * storagePerLevel;
    public float CurrentScanRange => baseScanRange + (scannerLevel - 1) * scanRangePerLevel;
    #endregion

    #region Events
    public event Action<int> OnSpeedUpgraded;
    public event Action<int> OnStorageUpgraded;
    public event Action<int> OnScannerUpgraded;
    #endregion

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        LoadStats();
    }

    private void LoadStats()
    {
        if (PlayerPreferences.Instance != null)
        {
            speedLevel = PlayerPreferences.Instance.Data.shipSpeedLevel;
            storageLevel = PlayerPreferences.Instance.Data.shipStorageLevel;
            scannerLevel = PlayerPreferences.Instance.Data.shipScannerLevel;
        }
    }

    #region Upgrades
    public void UpgradeSpeed()
    {
        speedLevel++;
        if (PlayerPreferences.Instance != null)
        {
            PlayerPreferences.Instance.UpgradeShipSpeed();
        }
        OnSpeedUpgraded?.Invoke(speedLevel);
        Debug.Log($"Ship speed upgraded to level {speedLevel} (Speed: {CurrentSpeed})");
    }

    public void UpgradeStorage()
    {
        storageLevel++;
        if (PlayerPreferences.Instance != null)
        {
            PlayerPreferences.Instance.UpgradeShipStorage();
        }
        OnStorageUpgraded?.Invoke(storageLevel);
        Debug.Log($"Ship storage upgraded to level {storageLevel} (Storage: {CurrentStorage})");
    }

    public void UpgradeScanner()
    {
        scannerLevel++;
        if (PlayerPreferences.Instance != null)
        {
            PlayerPreferences.Instance.UpgradeShipScanner();
        }
        OnScannerUpgraded?.Invoke(scannerLevel);
        Debug.Log($"Ship scanner upgraded to level {scannerLevel} (Range: {CurrentScanRange})");
    }
    #endregion

    #region Debug
    public void DebugPrintStats()
    {
        Debug.Log($"=== SHIP STATS ===");
        Debug.Log($"Speed Level: {speedLevel} (Current Speed: {CurrentSpeed})");
        Debug.Log($"Storage Level: {storageLevel} (Current Storage: {CurrentStorage})");
        Debug.Log($"Scanner Level: {scannerLevel} (Current Range: {CurrentScanRange})");
        Debug.Log($"==================");
    }
    #endregion
}