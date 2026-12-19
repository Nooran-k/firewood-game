using UnityEngine;
using UnityEngine.AI;

public class MonsterAI : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public NavMeshObstacle campfireSafeZone;
    public Animator monsterAnimator;

    [Header("Detection & Catch")]
    public float detectionRange = 18f;
    public float catchDistance = 1.8f;

    [Header("Speed Settings")]
    public float patrolSpeed = 3.5f;
    public float chaseSpeed = 7f;

    [Header("Patrol & Pause Settings")]
    public float patrolRadius = 35f;
    public float minWaitTime = 1.5f;
    public float maxWaitTime = 3.5f;

    [Header("Spawn Settings")]
    public float spawnDelay = 120f;
    public float minSpawnDistanceFromCampfire = 22f;

    [Header("Audio")]
    public AudioSource growlSource;
    public AudioClip growlClip;

    private NavMeshAgent agent;
    private Renderer[] monsterRenderers;
    private bool hasSpawned = false;
    private bool wasChasing = false;

    private bool isWaiting = false;
    private float waitTimer = 0f;
    private float currentWaitDuration = 2f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        monsterRenderers = GetComponentsInChildren<Renderer>();

        agent.speed = patrolSpeed;
        agent.enabled = false;
        SetMonsterVisible(false);

        Invoke(nameof(SpawnMonster), spawnDelay);
    }

    float GetSafeZoneRadius()
    {
        if (campfireSafeZone == null) return 0f;
        float maxScale = Mathf.Max(campfireSafeZone.transform.lossyScale.x, campfireSafeZone.transform.lossyScale.z);
        return campfireSafeZone.radius * maxScale;
    }

    void SpawnMonster()
    {
        Vector3 center = campfireSafeZone != null ? campfireSafeZone.transform.position : Vector3.zero;

        for (int i = 0; i < 15; i++)
        {
            Vector3 randomPoint = center + Random.insideUnitSphere * patrolRadius;
            randomPoint.y = 0f;

            if (Vector3.Distance(randomPoint, center) >= minSpawnDistanceFromCampfire)
            {
                if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, 10f, NavMesh.AllAreas))
                {
                    transform.position = hit.position;
                    break;
                }
            }
        }

        SetMonsterVisible(true);
        agent.enabled = true;
        hasSpawned = true;
        PickNewPatrolPoint();
    }

    void Update()
    {
        if (!hasSpawned || player == null) return;

        // get mosnter speed for animator
        if (monsterAnimator != null)
        {
            monsterAnimator.SetFloat("Speed", agent.velocity.magnitude);
        }

        Vector3 firePos = campfireSafeZone != null ? campfireSafeZone.transform.position : Vector3.zero;
        float safeRadius = GetSafeZoneRadius();
        bool playerIsSafe = Vector3.Distance(player.position, firePos) <= safeRadius;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        
        if (distanceToPlayer <= detectionRange && !playerIsSafe)
        {
            if (!wasChasing)
            {
                wasChasing = true;
                if (growlSource != null && growlClip != null)
                {
                    growlSource.PlayOneShot(growlClip);
                }
            }

            isWaiting = false;
            agent.isStopped = false;
            agent.speed = chaseSpeed;
            agent.SetDestination(player.position);

            if (distanceToPlayer <= catchDistance)
            {
                if (monsterAnimator != null)
                {
                    monsterAnimator.SetTrigger("Attack");
                }
                Debug.Log("GAME OVER: The monster caught you!");
                GameManager.Instance.TriggerLose("The monster caught you!");
            }
            return;
        }

        
        wasChasing = false;

        // PATROL & PAUSE STATE: Ignore player completely, return to slower patrol speed
        agent.speed = patrolSpeed;

        if (isWaiting)
        {
            waitTimer += Time.deltaTime;
            if (waitTimer >= currentWaitDuration)
            {
                isWaiting = false;
                agent.isStopped = false;
                PickNewPatrolPoint();
            }
        }
        else if (!agent.pathPending && agent.remainingDistance <= 1.2f)
        {
            isWaiting = true;
            waitTimer = 0f;
            currentWaitDuration = Random.Range(minWaitTime, maxWaitTime);
            agent.isStopped = true;
        }
    }

    void PickNewPatrolPoint()
    {
        Vector3 center = campfireSafeZone != null ? campfireSafeZone.transform.position : Vector3.zero;
        float safeRadius = GetSafeZoneRadius();

        for (int i = 0; i < 10; i++)
        {
            Vector3 randomDirection = center + Random.insideUnitSphere * patrolRadius;
            if (NavMesh.SamplePosition(randomDirection, out NavMeshHit hit, patrolRadius, NavMesh.AllAreas))
            {
                if (Vector3.Distance(hit.position, center) > safeRadius + 1f)
                {
                    agent.SetDestination(hit.position);
                    return;
                }
            }
        }
    }

    void SetMonsterVisible(bool visible)
    {
        foreach (Renderer r in monsterRenderers)
        {
            r.enabled = visible;
        }
    }
}