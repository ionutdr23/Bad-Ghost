using UnityEngine;

public class NoiseMaker : MonoBehaviour
{
    public float noiseRadius = 5f;
    public float minImpactSpeed = 3f;
    public LayerMask wallLayer;
    public AudioClip impactSound;
    private AudioSource audioSource;    

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnCollisionEnter(Collision collision)
    {
        float impactSpeed = collision.relativeVelocity.magnitude;

        if (impactSpeed < minImpactSpeed)
        {
            return;
        }

        Debug.Log(gameObject.name + " hit " + collision.gameObject.name + " at speed " + impactSpeed);
        audioSource.PlayOneShot(impactSound);
        MakeNoise();
    }

    void MakeNoise()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, noiseRadius);

        foreach (Collider hit in hits)
        {
            Tourist tourist = hit.GetComponent<Tourist>();
            if (tourist != null)
            {
                bool blocked = Physics.Linecast(transform.position, hit.transform.position, wallLayer);
                if (!blocked)
                {
                    tourist.HearNoise(this);
                }
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, noiseRadius);
    }
}