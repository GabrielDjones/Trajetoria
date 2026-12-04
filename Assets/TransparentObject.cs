
using UnityEngine;
using UnityEngine.Rendering;

public class TransparentObject : MonoBehaviour
{
    [Header("Transparency")]
    [Range(0f, 1f)]
    public float transparency = 0.29f;

    private Renderer[] renderers;
    private Material[][] materials;

    private void Awake()
    {
        // Busca todos os renderers da hierarquia
        renderers = GetComponentsInChildren<Renderer>(true);

        materials = new Material[renderers.Length][];

        for (int i = 0; i < renderers.Length; i++)
        {
            // Cria instâncias próprias dos materiais
            materials[i] = renderers[i].materials;
        }

        SetTransparency(transparency);

        Debug.Log(
            "TransparentObject: " + renderers.Length +
            " Renderers encontrados."
        );
    }

    public void SetTransparency(float value)
    {
        transparency = Mathf.Clamp01(value);

        foreach (Material[] materialGroup in materials)
        {
            foreach (Material mat in materialGroup)
            {
                if (mat == null)
                    continue;

                Color color = mat.HasProperty("_BaseColor")
                    ? mat.GetColor("_BaseColor")
                    : mat.color;

                color.a = transparency;

                if (mat.HasProperty("_BaseColor"))
                    mat.SetColor("_BaseColor", color);

                if (mat.HasProperty("_Color"))
                    mat.SetColor("_Color", color);

                ConfigureTransparency(mat);
            }
        }
    }

    private void ConfigureTransparency(Material mat)
    {
        // URP / Lit
        if (mat.HasProperty("_Surface"))
        {
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);

            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);

            mat.SetFloat("_ZWrite", 0f);

            mat.SetOverrideTag("RenderType", "Transparent");

            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.DisableKeyword("_ALPHAMODULATE_ON");

            mat.renderQueue = (int)RenderQueue.Transparent;
        }
        // Standard Shader
        else if (mat.HasProperty("_Mode"))
        {
            mat.SetFloat("_Mode", 3f);

            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);

            mat.SetFloat("_ZWrite", 0f);

            mat.SetOverrideTag("RenderType", "Transparent");

            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");

            mat.renderQueue = (int)RenderQueue.Transparent;
        }
        else
        {
            Debug.LogWarning(
                "Shader sem configuração de transparência conhecida: "
                + mat.shader.name
            );
        }
    }
}
