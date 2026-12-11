using UnityEngine;
using UnityEngine.AI;

public class NavmeshFornoraesonotherthanIneededone : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private float patrolRadius = 8f;
    [SerializeField] private float patrolWaitTime = 1f;
    [SerializeField] private float destinationSampleRadius = 2f;
    [SerializeField] private float minimumDistanceFromLastSpot = 2f;
    [SerializeField] private float speed = 3.5f;

    private Vector3 patrolCenter;
    private Vector3 lastDestination;
    private bool hasPatrolDestination;
    private bool hasReachedDestination;
    private float nextPatrolTime;

    private void Awake()
    {
        if (agent == null)
        {
            agent = GetComponent<NavMeshAgent>();
        }
    }

    private void Start()
    {
        if (agent == null)
        {
            Debug.LogWarning("Enemy_Big needs a NavMeshAgent.", this);
            enabled = false;
            return;
        }

        if (!agent.isOnNavMesh)
        {
            Debug.LogWarning("Enemy_Big must be positioned on a baked NavMesh.", this);
            enabled = false;
            return;
        }

        agent.speed = speed;
        agent.isStopped = false;
        patrolCenter = transform.position;
        ChoosePatrolDestination();
    }

    private void Update()
    {
        if (agent == null || !agent.isOnNavMesh)
        {
            return;
        }

        if (hasPatrolDestination
            && !agent.pathPending
            && agent.hasPath
            && agent.remainingDistance <= Mathf.Max(agent.stoppingDistance, 0.25f))
        {
            hasPatrolDestination = false;
            hasReachedDestination = true;
            nextPatrolTime = Time.time + patrolWaitTime;
        }

        if ((hasReachedDestination || !hasPatrolDestination)
            && Time.time >= nextPatrolTime)
        {
            hasReachedDestination = false;
            ChoosePatrolDestination();
        }
    }

    private void ChoosePatrolDestination()
    {
        for (int i = 0; i < 30; i++)
        {
            Vector3 randomPoint = patrolCenter + Random.insideUnitSphere * patrolRadius;

            if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, destinationSampleRadius, NavMesh.AllAreas)
                && Vector3.Distance(hit.position, lastDestination) >= minimumDistanceFromLastSpot
                && agent.SetDestination(hit.position))
            {
                lastDestination = hit.position;
                agent.isStopped = false;
                hasPatrolDestination = true;
                return;
            }
        }

        nextPatrolTime = Time.time + patrolWaitTime;
    }
}