using UnityEngine;
using TMPro;

public class HUDController : MonoBehaviour
{
    public static HUDController Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI coordinatesText;
    [SerializeField] private TextMeshProUGUI planetNameText;
    [SerializeField] private TextMeshProUGUI inventoryCountText;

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

    private void Update()
    {
        UpdateHUD();
    }

    private void UpdateHUD()
    {
        if (coordinatesText != null)
        {
            Transform player = GetPlayerTransform();
            if (player != null)
            {
                coordinatesText.text = $"X: {player.position.x:F1} Y: {player.position.y:F1}";
            }
        }

        if (planetNameText != null && GameManager.Instance != null)
        {
            if (GameManager.Instance.CurrentPlanet != null)
            {
                planetNameText.text = GameManager.Instance.CurrentPlanet.planetName;
            }
            else
            {
                planetNameText.text = "Space";
            }
        }

        if (inventoryCountText != null && InventorySystem.Instance != null)
        {
            int current = InventorySystem.Instance.GetTotalItemCount();
            int max = InventorySystem.Instance.MaxSlots;
            inventoryCountText.text = $"Inventory: {current}/{max}";
        }
    }

    private Transform GetPlayerTransform()
    {
        if (GameManager.Instance.CurrentState == GameManager.GameState.SpaceExploration)
        {
            var ship = FindObjectOfType<ShipController>();
            return ship?.transform;
        }
        else if (GameManager.Instance.CurrentState == GameManager.GameState.PlanetExploration)
        {
            var player = FindObjectOfType<PlayerController>();
            return player?.transform;
        }

        return null;
    }

    public void ShowMessage(string message, float duration = 3f)
    {
        Debug.Log($"[HUD] {message}");
        // TODO: Implement message display
    }
}