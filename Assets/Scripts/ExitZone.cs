using UnityEngine;

public class ExitZone : MonoBehaviour
{
    public GameManager gameManager;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Tourist"))
        {
            gameManager.TouristLeft();
            Destroy(other.gameObject);
        }
    }
}