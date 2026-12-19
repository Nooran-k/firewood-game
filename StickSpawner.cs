using UnityEngine;
using UnityEngine.AI;

public class StickSpawner : MonoBehaviour
{
    [Header("Prefab & References")]
    public GameObject stickPrefab;
    public Transform campfire;

    [Header("Spawn Area")]
    public float spawnRadius = 42f;
    public float minDistanceFromFire = 6f;//outside safe zone
    public float stickHeightY = 0.1f;

    [Header("Spawn Counts & Timing")]
    public int initialSticks = 12;
    public int maxActiveSticks = 15;
    public float spawnInterval = 8f;

    private float timer;

    void Start()
    {
        for (int i = 0; i < initialSticks; i++)
        {
            SpawnSingleStick();
        }
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;

            // #sticks 
            int currentSticks = GameObject.FindGameObjectsWithTag("Interactable").Length - 1;
            if (currentSticks < maxActiveSticks)
            {
                SpawnSingleStick();
            }
        }
    }

    void SpawnSingleStick()
    {
        if (stickPrefab == null) return;

        Vector3 center = campfire != null ? campfire.position : Vector3.zero;

        // Try up to 15 random spots to find a valid walkable point outside the safe zone
        for (int i = 0; i < 15; i++)
        {
            Vector3 randomPoint = center + Random.insideUnitSphere * spawnRadius;
            randomPoint.y = 0f;

            if (Vector3.Distance(randomPoint, center) >= minDistanceFromFire)
            {
                if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, 5f, NavMesh.AllAreas))
                {
                    Vector3 spawnPos = new Vector3(hit.position.x, stickHeightY, hit.position.z);
                    Quaternion randomRot = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

                    Instantiate(stickPrefab, spawnPos, randomRot);
                    return;
                }
            }
        }
    }
}