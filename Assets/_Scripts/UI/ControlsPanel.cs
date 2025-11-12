using TMPro;
using UnityEngine;
using Button = UnityEngine.UI.Button;

public class ControlsPanel : MonoBehaviour
{
    [Header("Rebind Button Prefab")]
    [SerializeField] private GameObject rebindButtonPrefab;

    [Header("Content Container")]
    [SerializeField] private Transform rebindButtonsContainer;

    [Header("Reset Button")]
    [SerializeField] private Button resetAllButton;

    [Header("Actions to Display")]
    [SerializeField]
    private string[] actionNames = new string[]
    {
        "Move",
        "Jump",
        "Interact",
        "Mine",
        "Pause"
    };

    [SerializeField]
    private string[] actionDisplayNames = new string[]
    {
        "Move",
        "Jump",
        "Interact",
        "Mine Resources",
        "Pause Menu"
    };

    private void Start()
    {
        GenerateRebindButtons();
        SetupResetButton();
    }

    private void OnEnable()
    {
        RefreshButtonDisplays();
    }

    private void GenerateRebindButtons()
    {
        if (rebindButtonPrefab == null)
        {
            Debug.LogError("RebindButtonPrefab not assigned!");
            return;
        }

        if (rebindButtonsContainer == null)
        {
            Debug.LogError("RebindButtonsContainer not assigned!");
            return;
        }

        foreach (Transform child in rebindButtonsContainer)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < actionNames.Length && i < actionDisplayNames.Length; i++)
        {
            CreateRebindButton(actionNames[i], actionDisplayNames[i]);
        }

        Debug.Log($"Generated {actionNames.Length} rebind buttons");
    }

    private void CreateRebindButton(string actionName, string displayName)
    {
        GameObject buttonObj = Instantiate(rebindButtonPrefab, rebindButtonsContainer);
        buttonObj.name = "RebindButton_" + actionName;

        RebindButton rebindButton = buttonObj.GetComponent<RebindButton>();
        if (rebindButton != null)
        {
            rebindButton.Initialize(actionName, displayName);
        }
        else
        {
            Debug.LogError("RebindButton component not found on prefab!");
        }
    }

    private void SetupResetButton()
    {
        if (resetAllButton != null)
        {
            resetAllButton.onClick.AddListener(ResetAllBindings);
        }
    }

    private void RefreshButtonDisplays()
    {
        if (rebindButtonsContainer == null)
            return;

        RebindButton[] buttons = rebindButtonsContainer.GetComponentsInChildren<RebindButton>();
        foreach (var button in buttons)
        {
            button.UpdateBindingDisplay();
        }
    }

    public void ResetAllBindings()
    {
        if (InputRebindManager.Instance != null)
        {
            InputRebindManager.Instance.ResetAllBindings();
            RefreshButtonDisplays();
            Debug.Log("All bindings reset to default");
        }
    }
}