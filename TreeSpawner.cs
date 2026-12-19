using UnityEngine;

public class TreeSpawner : MonoBehaviour
{
    [Header("Tree Setup")]
    public GameObject[] treePrefabs;
    public Transform treesParent;

    [Header("Spawn Settings")]
    public int treeCount = 60;
    public float mapHalfSize = 46f;//inside border
    public float clearRadius = 10f;//ouside safe zone

    [ContextMenu("Spawn Trees")]
    public void SpawnTrees()
    {
        if (treePrefabs == null || treePrefabs.Length == 0) return;

        for (int i = 0; i < treeCount; i++)
        {
            Vector3 randomPos = new Vector3(
                Random.Range(-mapHalfSize, mapHalfSize),
                0f,
                Random.Range(-mapHalfSize, mapHalfSize)
            );

            
            if (Vector3.Distance(Vector3.zero, randomPos) < clearRadius)
            {
                i--;
                continue;
            }

            GameObject prefab = treePrefabs[Random.Range(0, treePrefabs.Length)];
            GameObject tree = Instantiate(prefab, randomPos, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f), treesParent);

            
            float scale = Random.Range(0.85f, 1.25f);//random height
            tree.transform.localScale *= scale;
        }
    }

    [ContextMenu("Clear Trees")]
    public void ClearTrees()
    {
        if (treesParent == null) return;

        for (int i = treesParent.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(treesParent.GetChild(i).gameObject);
        }
    }
}