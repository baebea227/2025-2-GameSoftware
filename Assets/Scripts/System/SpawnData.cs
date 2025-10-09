using UnityEngine;

[CreateAssetMenu(fileName = "SpawnData", menuName = "Game/Spawn Data", order = 1)]
public class SpawnData : ScriptableObject
{
    [Header("Enemy Prefab")]
    public GameObject enemyPrefab;      // 소환할 적 프리팹

    [Header("Spawn Settings")]
    public int enemyCount = 1;          // 적의 총 수
    public float totalSpawnTime = 5f;   // 모든 적이 소환되는 총 시간(초)
}
