using UnityEngine;

public class NoiseMaker : MonoBehaviour
{
    public float noiseRadius = 5f;
    public float minImpactSpeed = 3f;

    void OnCollisionEnter(Collision collision)
    {
        float impactSpeed = collision.relativeVelocity.magnitude;

        if (impactSpeed < minImpactSpeed)
        {
            return;
        }

        Debug.Log(gameObject.name + " hit " + collision.gameObject.name + " at speed " + impactSpeed);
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
                tourist.HearNoise();
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, noiseRadius);
    }
}