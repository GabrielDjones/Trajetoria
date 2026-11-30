using UnityEngine;

public class BirdFlockController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private MaekoStudio.Flock.MaekoFlock flock;
    [SerializeField] private Transform dirigivel;
    [SerializeField] private PoopScreenEffect poopEffect;
    [SerializeField] private Transform attackCenter;

    [Header("Ataque")]
    [SerializeField] private float detectDistance = 12f;
    [SerializeField] private float minAttackInterval = 0.5f;
    [SerializeField] private float maxAttackInterval = 1.5f;

    [Header("Audio")]
    [SerializeField] private AudioSource wingsSource;
    [SerializeField] private AudioSource poopSource;
    [SerializeField] private AudioClip wingsClip;
    [SerializeField] private AudioClip poopClip;

    [SerializeField] private float soundDistance = 70f;
    [SerializeField] private float maxWingsVolume = 0.7f;
    [SerializeField] private float fadeSpeed = 2f;

    private float attackTimer;

    private void Start()
    {
        if (wingsSource != null)
        {
            wingsSource.clip = wingsClip;
            wingsSource.loop = true;
            wingsSource.volume = 0f;
            wingsSource.playOnAwake = false;
        }
    }

    private void Update()
    {
        if (flock == null || dirigivel == null || poopEffect == null)
            return;

        Vector3 center = attackCenter != null
            ? attackCenter.position
            : flock.transform.position;

        float distance = Vector3.Distance(
            center,
            dirigivel.position
        );

        UpdateWingsSound(distance);

        if (distance > detectDistance)
        {
            attackTimer = 0f;
            return;
        }

        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0f)
        {
            Attack();

            attackTimer = Random.Range(
                minAttackInterval,
                maxAttackInterval
            );
        }
    }

    private void Attack()
    {
        poopEffect.Show();

        if (poopSource != null && poopClip != null)
            poopSource.PlayOneShot(poopClip);
    }

    private void UpdateWingsSound(float distance)
    {
        if (wingsSource == null || wingsClip == null)
            return;

        float targetVolume = 0f;

        if (distance <= soundDistance)
        {
            targetVolume = (1f - Mathf.Clamp01(
                distance / soundDistance)) * maxWingsVolume;

            if (!wingsSource.isPlaying)
                wingsSource.Play();
        }

        wingsSource.volume = Mathf.MoveTowards(
            wingsSource.volume,
            targetVolume,
            fadeSpeed * Time.deltaTime
        );

        if (distance > soundDistance &&
            wingsSource.volume <= 0.001f)
        {
            wingsSource.Stop();
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (flock == null)
            return;

        Vector3 center = attackCenter != null
            ? attackCenter.position
            : flock.transform.position;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(center, detectDistance);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(center, soundDistance);
    }
}