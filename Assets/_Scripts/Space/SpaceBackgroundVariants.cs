using UnityEngine;

[CreateAssetMenu(fileName = "SpaceBackgroundVariant", menuName = "Nowhere/Space Background Variant")]
public class SpaceBackgroundVariant : ScriptableObject
{
    [Header("Colors")]
    public Color deepSpaceColor = new Color(0.02f, 0.02f, 0.05f, 1f);
    public Color nebulaColor1 = new Color(0.3f, 0.1f, 0.5f, 1f);
    public Color nebulaColor2 = new Color(0.1f, 0.3f, 0.6f, 1f);

    [Header("Parameters")]
    [Range(0, 1)] public float starDensity = 0.5f;
    [Range(0, 2)] public float starBrightness = 1f;
    [Range(0, 1)] public float nebulaIntensity = 0.5f;
    [Range(0, 5)] public float nebulaTurbulence = 1f;

    [Header("Description")]
    public string variantName = "Default";
    [TextArea] public string description = "";

    public void ApplyToMaterial(Material mat)
    {
        if (mat == null) return;

        mat.SetColor("_DeepSpaceColor", deepSpaceColor);
        mat.SetColor("_NebulaColor1", nebulaColor1);
        mat.SetColor("_NebulaColor2", nebulaColor2);
        mat.SetFloat("_StarDensity", starDensity);
        mat.SetFloat("_StarBrightness", starBrightness);
        mat.SetFloat("_NebulaIntensity", nebulaIntensity);
        mat.SetFloat("_NebulaTurbulence", nebulaTurbulence);
    }
}