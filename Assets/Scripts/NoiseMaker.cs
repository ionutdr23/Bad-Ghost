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
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, noiseRadius);
    }
}