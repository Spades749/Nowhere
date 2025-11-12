using UnityEngine;
using TMPro;
using Button = UnityEngine.UI.Button;

public class RebindButton : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI actionNameText;
    [SerializeField] private TextMeshProUGUI bindingText;
    [SerializeField] private Button rebindButton;
    
    private string actionName;
    private string displayName;
    private bool isRebinding = false;

    private void Awake()
    {
        if (rebindButton != null)
        {
            rebindButton.onClick.AddListener(StartRebinding);
        }
    }

    public void Initialize(string action, string display)
    {
        actionName = action;
        displayName = display;

        if (actionNameText != null)
        {
            actionNameText.text = displayName;
        }

        UpdateBindingDisplay();
    }

    public void UpdateBindingDisplay()
    {
        if (InputRebindManager.Instance == null || bindingText == null)
            return;

        string binding = InputRebindManager.Instance.GetBindingDisplayString(actionName);
        bindingText.text = binding;
    }

    private void StartRebinding()
    {
        if (isRebinding || InputRebindManager.Instance == null)
            return;

        isRebinding = true;

        if (bindingText != null)
        {
            bindingText.text = "Press a key...";
            bindingText.color = Color.yellow;
        }

        InputRebindManager.Instance.StartRebinding(
            actionName,
            OnRebindComplete,
            OnRebindCanceled
        );
    }

    private void OnRebindComplete(string newBinding)
    {
        isRebinding = false;

        if (bindingText != null)
        {
            bindingText.text = newBinding;
            bindingText.color = Color.white;
        }

        Debug.Log($"Rebound {actionName} to {newBinding}");
    }

    private void OnRebindCanceled()
    {
        isRebinding = false;

        if (bindingText != null)
        {
            bindingText.color = Color.white;
        }

        UpdateBindingDisplay();
        Debug.Log($"Rebinding canceled for {actionName}");
    }
}