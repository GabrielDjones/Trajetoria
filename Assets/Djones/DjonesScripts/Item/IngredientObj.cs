using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class IngredientOBJ : MonoBehaviour
{
    [Header("Impact Settings")]
    public float impactMultiplier = 1f;
    public float maxImpact = 100f;

    private float currentImpact;
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void ApplyImpact(float impact)
    {
        float finalImpact = impact * impactMultiplier;

        currentImpact += finalImpact;
        currentImpact = Mathf.Clamp(currentImpact, 0, maxImpact);

        Debug.Log($"{gameObject.name} recebeu impacto: {finalImpact}");
    }

    private void OnCollisionEnter(Collision collision)
    {
        float impact = collision.relativeVelocity.magnitude * rb.mass;

        if (impact > 1f)
        {
            ApplyImpact(impact);
        }
    }
}