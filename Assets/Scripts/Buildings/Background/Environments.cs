// 20223085 배상혁

using UnityEngine;
using System.Collections.Generic;

public class RandomSpawner : MonoBehaviour
{
    public GameObject[] prefabPool;
    public GameObject[] rotatePrefabPool;

    [System.Serializable]
    public struct SpawnArea
    {
        public Vector2 center;
        public Vector2 size; // width, height
    }

    public SpawnArea[] areas;
    public float minDistance = 1.0f;
    public int maxAttempts = 20;

    private List<GameObject> spawnedObjects = new List<GameObject>();

    void OnEnable()
    {
        SpawnRandomPrefabs();
    }

    void SpawnRandomPrefabs()
    {
        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            foreach (var area in areas)
            {
                TrySpawnInArea(area);
            }
        }
    }

    void TrySpawnInArea(SpawnArea area)
    {
        bool rotatePrefab = Random.Range(0, 2) == 0;

        GameObject[] targetPool = rotatePrefab ? rotatePrefabPool : prefabPool;
        if (targetPool.Length == 0) return;

        GameObject prefab = targetPool[Random.Range(0, targetPool.Length)];

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            Vector3 pos = GetRandomPointInArea(area);

            if (IsValidPosition(pos, minDistance))
            {
                Quaternion rot = rotatePrefab
                    ? Quaternion.Euler(0, 0, Random.Range(-30f, 30f))
                    : Quaternion.identity;

                GameObject obj = Instantiate(prefab, pos, rot);
                spawnedObjects.Add(obj);
                return;
            }
        }
    }

    Vector3 GetRandomPointInArea(SpawnArea area)
    {
        float halfX = area.size.x / 2f;
        float halfY = area.size.y / 2f;

        float x = Random.Range(area.center.x - halfX, area.center.x + halfX);
        float y = Random.Range(area.center.y - halfY, area.center.y + halfY);

        return new Vector3(x, y, 0f);
    }

    bool IsValidPosition(Vector3 pos, float minDist)
    {
        foreach (var obj in spawnedObjects)
        {
            if (obj == null) continue;

            Collider2D c1 = obj.GetComponent<Collider2D>();
            if (c1 == null) continue;

            float dist = Vector2.Distance(pos, obj.transform.position);
            if (dist < minDist)
                return false;
        }

        return true;
    }
}
