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
    public GameManager gameManager;
    public float hitPenalty = 10f;
    public float wanderSpeed = 2f;
    public float calmDownTime = 15f;
    public AudioClip nervousSound;
    public AudioClip fleeSound;

    private AudioSource audioSource;
    private NoiseMaker lastSource;
    private float calmTime = 0f;
    private float nextScareTime = 0f;
    private NavMeshAgent agent;
    private int index = 0;
    private Animator animator;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        agent = GetComponent<NavMeshAgent>();
        GoToCurrentPoint();
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (state == TouristState.Nervous && Time.time >= calmTime)
        {
            state = TouristState.Wandering;
            agent.speed = wanderSpeed;
        }

        if (state != TouristState.Fleeing)
        {
            Patrol();
        }
        animator.SetFloat("Speed", agent.velocity.magnitude);
    }

    public void HearNoise(NoiseMaker source)
    {
        if (state == TouristState.Fleeing || Time.time < nextScareTime || source == lastSource)
        {
            return;
        }

        nextScareTime = Time.time + scareCooldown;
        lastSource = source;

        if (state == TouristState.Wandering)
        {
            state = TouristState.Nervous;
            agent.speed = nervousSpeed;
            calmTime = Time.time + calmDownTime;
            audioSource.PlayOneShot(nervousSound);
        }
        else
        {
            state = TouristState.Fleeing;
            agent.speed = fleeSpeed;
            agent.SetDestination(exitPoint.position);
            audioSource.PlayOneShot(fleeSound);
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

    void OnCollisionEnter(Collision collision)
    {
        bool isThrowable = collision.gameObject.CompareTag("canPickUp");
        bool isFastHit = collision.relativeVelocity.magnitude >= 3f;

        if (isThrowable && isFastHit)
        {
            gameManager.LoseTime(hitPenalty);
        }
    }
}