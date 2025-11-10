using UnityEngine;

public class PlanetObject : MonoBehaviour
{
    [Header("Planet Data")]
    [SerializeField] private PlanetData planetData;

    public PlanetData Data
    {
        get => planetData;
        set => planetData = value;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log($"Player entered planet: {planetData.planetName}");

            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetNearbyPlanet(planetData);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log($"Player left planet: {planetData.planetName}");

            if (GameManager.Instance != null)
            {
                GameManager.Instance.ClearNearbyPlanet();
            }
        }
    }
}