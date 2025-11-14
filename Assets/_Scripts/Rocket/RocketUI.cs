using UnityEngine;
using TMPro;

public class RocketUI : MonoBehaviour
{
    public static RocketUI Instance { get; private set; }
    
    [Header("UI References")]
    [SerializeField] private GameObject promptPanel;
    [SerializeField] private TextMeshProUGUI promptText;
    
    [Header("Prompt Messages")]
    [SerializeField] private string callRocketMessage = "Press [R] to call rocket";
    [SerializeField] private string boardRocketMessage = "Press [R] to board rocket";
    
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
        
        HidePrompt();
    }
    
    public void ShowCallRocketPrompt()
    {
        if (promptPanel != null && promptText != null)
        {
            promptText.text = callRocketMessage;
            promptPanel.SetActive(true);
        }
    }
    
    public void ShowBoardRocketPrompt()
    {
        if (promptPanel != null && promptText != null)
        {
            promptText.text = boardRocketMessage;
            promptPanel.SetActive(true);
        }
    }
    
    public void HidePrompt()
    {
        if (promptPanel != null)
        {
            promptPanel.SetActive(false);
        }
    }
    
    public void UpdatePromptKey(string key)
    {
        callRocketMessage = callRocketMessage.Replace("[R]", $"[{key}]");
        boardRocketMessage = boardRocketMessage.Replace("[R]", $"[{key}]");
    }
}
