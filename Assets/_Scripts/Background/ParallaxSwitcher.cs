using UnityEngine;

public class SimpleParallaxSwitcher : MonoBehaviour
{
    [Header("Parallax GameObjects (assignes dans la scene)")]
    [SerializeField] private GameObject forestParallax;
    [SerializeField] private GameObject desertParallax;
    [SerializeField] private GameObject aquaticParallax;
    
    private void Awake()
    {
        DisableAllParallax();
    }
    
    public void ActivateParallaxForPlanet(PlanetType planetType)
    {
        DisableAllParallax();
        
        switch (planetType)
        {
            case PlanetType.Forest:
                if (forestParallax != null)
                {
                    forestParallax.SetActive(true);
                    Debug.Log("Forest parallax activated");
                }
                break;
                
            case PlanetType.Desert:
            case PlanetType.Rocky: 
                if (desertParallax != null)
                {
                    desertParallax.SetActive(true);
                    Debug.Log("Desert/Rocky parallax activated");
                }
                break;
                
            case PlanetType.Aquatic:
                if (aquaticParallax != null)
                {
                    aquaticParallax.SetActive(true);
                    Debug.Log("Aquatic parallax activated");
                }
                break;
                
            default:
                Debug.LogWarning($"No parallax configured for planet type: {planetType}");
                break;
        }
    }
    
    private void DisableAllParallax()
    {
        if (forestParallax != null) forestParallax.SetActive(false);
        if (desertParallax != null) desertParallax.SetActive(false);
        if (aquaticParallax != null) aquaticParallax.SetActive(false);
    }
}