using UnityEngine;

public class PlanetVisualIndicator : MonoBehaviour
{
    [Header("Indicator Settings")]
    [SerializeField] private GameObject indicatorPrefab;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color interactableColor = Color.green;

    private GameObject currentIndicator;
    private SpriteRenderer indicatorRenderer;

    private void Start()
    {
        CreateIndicator();
    }

    private void CreateIndicator()
    {
        if (indicatorPrefab != null)
        {
            currentIndicator = Instantiate(indicatorPrefab, transform);
            indicatorRenderer = currentIndicator.GetComponent<SpriteRenderer>();
        }
        else
        {
            currentIndicator = new GameObject("Indicator");
            currentIndicator.transform.SetParent(transform);
            currentIndicator.transform.localPosition = Vector3.zero;

            indicatorRenderer = currentIndicator.AddComponent<SpriteRenderer>();
            indicatorRenderer.sprite = CreateCircleSprite();
            indicatorRenderer.sortingOrder = -5;
        }

        SetIndicatorVisible(false);
    }

    public void SetIndicatorVisible(bool visible)
    {
        if (currentIndicator != null)
        {
            currentIndicator.SetActive(visible);
        }
    }

    public void SetIndicatorColor(bool canInteract)
    {
        if (indicatorRenderer != null)
        {
            indicatorRenderer.color = canInteract ? interactableColor : normalColor;
        }
    }

    private Sprite CreateCircleSprite()
    {
        int resolution = 64;
        Texture2D texture = new Texture2D(resolution, resolution);

        Vector2 center = new Vector2(resolution / 2f, resolution / 2f);
        float radius = resolution / 2f - 2;

        for (int x = 0; x < resolution; x++)
        {
            for (int y = 0; y < resolution; y++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);

                if (distance > radius - 2 && distance < radius)
                {
                    texture.SetPixel(x, y, Color.white);
                }
                else
                {
                    texture.SetPixel(x, y, Color.clear);
                }
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, resolution, resolution), new Vector2(0.5f, 0.5f));
    }
}