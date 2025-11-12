using UnityEngine;

public class InGameMenuManager : MonoBehaviour
{
    public static InGameMenuManager Instance { get; private set; }

    [Header("Prefab")]
    [SerializeField] private GameObject inGameMenuPrefab;

    private GameObject inGameMenuInstance;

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

    public void LoadInGameMenu()
    {
        if (inGameMenuInstance != null)
        {
            Debug.LogWarning("InGameMenu already loaded");
            return;
        }

        if (inGameMenuPrefab == null)
        {
            Debug.LogError("InGameMenuPrefab not assigned!");
            return;
        }

        inGameMenuInstance = Instantiate(inGameMenuPrefab);
        inGameMenuInstance.name = "InGameMenu";
        Debug.Log("InGameMenu loaded");
    }

    public void UnloadInGameMenu()
    {
        if (inGameMenuInstance != null)
        {
            Destroy(inGameMenuInstance);
            inGameMenuInstance = null;
            Debug.Log("InGameMenu unloaded");
        }
    }
}