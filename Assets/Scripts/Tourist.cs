using UnityEngine;
using UnityEngine.AI;

public class Tourist : MonoBehaviour
{
    public Transform[] points;

    private NavMeshAgent agent;
    private int index = 0;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        GoToCurrentPoint();
    }

    void Update()
    {
        Patrol();
    }

    void Patrol()
    {
        if (points.Length == 0 || agent.pathPending)
        {
            return;
        }

        if (agent.remainingDistance <= agent.stoppingDistance + 0.1f)
        {
            index = (index + 1) % points.Length;
            GoToCurrentPoint();
        }
    }

    void GoToCurrentPoint()
    {
        if (points.Length > 0)
        {
            agent.SetDestination(points[index].position);
        }
    }
}