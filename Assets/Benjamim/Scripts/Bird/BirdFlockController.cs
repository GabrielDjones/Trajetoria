
using UnityEngine;
using System.Collections;

public class BirdFlockController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private MaekoStudio.Flock.MaekoFlock flock;
    [SerializeField] private Transform dirigivel;
    [SerializeField] private PoopScreenEffect poopEffect;

    [Header("Configuracao")]
    [SerializeField] private float detectDistance = 40f;
    [SerializeField] private float attackCooldown = 20f;

    private float cooldownTimer;
    private bool wasInRange;
    private bool attacking;

    void Update()
    {
        if (flock == null || dirigivel == null || poopEffect == null)
            return;

        cooldownTimer -= Time.deltaTime;

        float distance = Vector3.Distance(
            flock.transform.position,
            dirigivel.position
        );

        bool inRange = distance <= detectDistance;

        if (inRange && !wasInRange && cooldownTimer <= 0f && !attacking)
        {
            StartCoroutine(AttackSequence());
        }

        wasInRange = inRange;
    }

    private IEnumerator AttackSequence()
    {
        attacking = true;
        cooldownTimer = attackCooldown;

        poopEffect.Show();

        yield return new WaitForSeconds(poopEffect.Duration);

        attacking = false;
    }
}
