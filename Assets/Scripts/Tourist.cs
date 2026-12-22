using UnityEngine;
using UnityEngine.AI;

public enum TouristState { Wandering, Nervous, Fleeing }

public class Tourist : MonoBehaviour
{
    public Transform[] points;

    public Transform exitPoint;
    public float nervousSpeed = 3.5f;
    public float fleeSpeed = 5f;
    public float scareCooldown = 2f;
    public TouristState state = TouristState.Wandering;

    private float nextScareTime = 0f;

    private NavMeshAgent agent;
    private int index = 0;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        GoToCurrentPoint();
    }

    void Update()
    {
        if (state != TouristState.Fleeing)
        {
            Patrol();
        }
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

    public void HearNoise()
    {
        if (state == TouristState.Fleeing || Time.time < nextScareTime)
        {
            return;
        }

        nextScareTime = Time.time + scareCooldown;

        if (state == TouristState.Wandering)
        {
            state = TouristState.Nervous;
            agent.speed = nervousSpeed;
        }
        else
        {
            state = TouristState.Fleeing;
            agent.speed = fleeSpeed;
            agent.SetDestination(exitPoint.position);
        }
    }
}