using UnityEngine;
using UnityEngine.InputSystem;
using System;
using System.Collections.Generic;

public class InputRebindManager : MonoBehaviour
{
    public static InputRebindManager Instance { get; private set; }

    [Header("Input Actions Asset")]
    [SerializeField] private InputActionAsset inputActions;

    private InputActionRebindingExtensions.RebindingOperation rebindingOperation;
    private Dictionary<string, InputAction> actionCache = new Dictionary<string, InputAction>();

    public event Action<string, string> OnRebindComplete;
    public event Action<string> OnRebindStarted;
    public event Action OnRebindCanceled;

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

        InitializeActionCache();
    }

    private void Start()
    {
        LoadBindings();
    }

    private void InitializeActionCache()
    {
        if (inputActions == null)
        {
            Debug.LogError("InputActionAsset not assigned to InputRebindManager!");
            return;
        }

        actionCache.Clear();

        foreach (var actionMap in inputActions.actionMaps)
        {
            foreach (var action in actionMap.actions)
            {
                string key = actionMap.name + "/" + action.name;
                actionCache[key] = action;
                
                if (!actionCache.ContainsKey(action.name))
                {
                    actionCache[action.name] = action;
                }
            }
        }

        Debug.Log($"InputRebindManager: {actionCache.Count} actions cached");
    }

    public void LoadBindings()
    {
        if (PlayerPreferences.Instance == null || PlayerPreferences.Instance.Data.keyBindings == null)
        {
            Debug.LogWarning("Cannot load bindings: PlayerPreferences not ready");
            return;
        }

        int loadedCount = 0;

        foreach (var binding in PlayerPreferences.Instance.Data.keyBindings)
        {
            string actionName = binding.Key;
            string bindingPath = binding.Value;

            if (actionCache.ContainsKey(actionName))
            {
                InputAction action = actionCache[actionName];

                for (int i = 0; i < action.bindings.Count; i++)
                {
                    if (action.bindings[i].isComposite || action.bindings[i].isPartOfComposite)
                        continue;

                    action.ApplyBindingOverride(i, bindingPath);
                    loadedCount++;
                    break;
                }
            }
        }

        Debug.Log($"InputRebindManager: Loaded {loadedCount} custom bindings");
    }

    public void StartRebinding(string actionName, Action<string> onComplete, Action onCanceled = null)
    {
        if (!actionCache.ContainsKey(actionName))
        {
            Debug.LogError($"Action '{actionName}' not found in cache!");
            Debug.Log($"Available actions: {string.Join(", ", actionCache.Keys)}");
            return;
        }

        InputAction action = actionCache[actionName];

        int bindingIndex = GetFirstKeyboardMouseBinding(action);
        if (bindingIndex == -1)
        {
            Debug.LogError($"No keyboard/mouse binding found for {actionName}");
            return;
        }

        action.Disable();

        OnRebindStarted?.Invoke(actionName);

        rebindingOperation = action.PerformInteractiveRebinding(bindingIndex)
            .WithControlsExcluding("Mouse")
            .WithControlsExcluding("<Keyboard>/anyKey")
            .WithCancelingThrough("<Keyboard>/escape")
            .OnMatchWaitForAnother(0.1f)
            .OnComplete(operation => HandleRebindComplete(actionName, bindingIndex, onComplete))
            .OnCancel(operation => HandleRebindCancel(action, onCanceled))
            .Start();
    }

    private int GetFirstKeyboardMouseBinding(InputAction action)
    {
        for (int i = 0; i < action.bindings.Count; i++)
        {
            var binding = action.bindings[i];

            if (binding.isComposite || binding.isPartOfComposite)
                continue;

            string path = binding.effectivePath.ToLower();
            if (path.Contains("keyboard") || path.Contains("mouse"))
            {
                return i;
            }
        }
        return -1;
    }

    private void HandleRebindComplete(string actionName, int bindingIndex, Action<string> onComplete)
    {
        if (rebindingOperation != null)
        {
            InputAction action = actionCache[actionName];
            string newBinding = action.bindings[bindingIndex].effectivePath;

            if (PlayerPreferences.Instance != null)
            {
                PlayerPreferences.Instance.SetKeyBinding(actionName, newBinding);
            }

            rebindingOperation.Dispose();
            rebindingOperation = null;

            action.Enable();

            string displayString = GetBindingDisplayString(actionName);
            OnRebindComplete?.Invoke(actionName, displayString);
            onComplete?.Invoke(displayString);
        }
    }

    private void HandleRebindCancel(InputAction action, Action onCanceled)
    {
        if (rebindingOperation != null)
        {
            rebindingOperation.Dispose();
            rebindingOperation = null;
        }

        action.Enable();
        OnRebindCanceled?.Invoke();
        onCanceled?.Invoke();
    }

    public void CancelRebind()
    {
        rebindingOperation?.Cancel();
    }

    public string GetBindingDisplayString(string actionName)
    {
        if (!actionCache.ContainsKey(actionName))
            return "Not Bound";

        InputAction action = actionCache[actionName];
        int bindingIndex = GetFirstKeyboardMouseBinding(action);

        if (bindingIndex == -1)
            return "Not Bound";

        return action.GetBindingDisplayString(bindingIndex);
    }

    public void ResetBinding(string actionName)
    {
        if (!actionCache.ContainsKey(actionName))
            return;

        InputAction action = actionCache[actionName];
        int bindingIndex = GetFirstKeyboardMouseBinding(action);

        if (bindingIndex == -1)
            return;

        action.RemoveBindingOverride(bindingIndex);

        if (PlayerPreferences.Instance != null && PlayerPreferences.Instance.Data.keyBindings != null)
        {
            if (PlayerPreferences.Instance.Data.keyBindings.ContainsKey(actionName))
            {
                PlayerPreferences.Instance.Data.keyBindings.Remove(actionName);
                PlayerPreferences.Instance.SavePreferences();
            }
        }

        OnRebindComplete?.Invoke(actionName, GetBindingDisplayString(actionName));
    }

    public void ResetAllBindings()
    {
        foreach (var action in actionCache.Values)
        {
            action.RemoveAllBindingOverrides();
        }

        if (PlayerPreferences.Instance != null && PlayerPreferences.Instance.Data != null)
        {
            PlayerPreferences.Instance.Data.keyBindings.Clear();
            PlayerPreferences.Instance.SavePreferences();
        }

        foreach (var actionName in actionCache.Keys)
        {
            OnRebindComplete?.Invoke(actionName, GetBindingDisplayString(actionName));
        }

        Debug.Log("All bindings reset to default");
    }

    private void OnDestroy()
    {
        rebindingOperation?.Dispose();
    }
}