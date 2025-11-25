using UnityEngine;

public class RandomSpawner : MonoBehaviour
{
    public GameObject[] prefabPool;
    public Transform[] spawnPoints;
    public float randomRange = 1.0f;

    void OnEnable()
    {
        SpawnRandomPrefabs();
    }

    void SpawnRandomPrefabs()
    {
        if (prefabPool.Length == 0 || spawnPoints.Length == 0) return;

        for (int i = 0; i < spawnPoints.Length; i++)
        {
            // 1. 프리팹 랜덤 선택
            int randomIndex = Random.Range(0, prefabPool.Length);
            GameObject selectedPrefab = prefabPool[randomIndex];

            // 2. 위치 계산
            Vector3 randomOffset = new Vector3(
                Random.Range(-randomRange, randomRange),
                Random.Range(-randomRange, randomRange),
                Random.Range(-randomRange, randomRange)
            );
            Vector3 finalPosition = spawnPoints[i].position + randomOffset;
            finalPosition.z = 0;

            float randomZAngle = Random.Range(-90f, 90f);
            Quaternion randomRotation = Quaternion.Euler(0, 0, randomZAngle);

            Instantiate(selectedPrefab, finalPosition, randomRotation);
        }
    }
}