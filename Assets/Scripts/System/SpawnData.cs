using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SpawnData", menuName = "Game/Spawn Data", order = 1)]
public class SpawnData : ScriptableObject
{
    [System.Serializable]
    public class SpawnDataElement
    {
        public GameObject enemyPrefab;
        public int enemyCount = 1;
        public float totalSpawnTime = 5f;   // 이 Element에서 적들이 다 뿌려지는 데 걸리는 시간
        public float latency = 0f;          // 이 Element 시작 전에 기다릴 시간
    }

    [Header("Enemy Prefab")]
    public List<SpawnDataElement> spawnData = new List<SpawnDataElement>();

    // 1) 웨이브가 언제까지 적을 뿌리는지 (마지막 스폰이 끝나는 시점)
    public float GetWaveDuration()
    {
        float maxEnd = 0f;

        foreach (var e in spawnData)
        {
            if (e == null) continue;

            float end = e.latency + e.totalSpawnTime;
            if (end > maxEnd)
                maxEnd = end;
        }

        return maxEnd;
    }

    // 2) 웨이브 전체 적 수
    public int GetTotalEnemyCount()
    {
        int sum = 0;

        foreach (var e in spawnData)
        {
            if (e == null) continue;
            if (e.enemyCount > 0)
                sum += e.enemyCount;
        }

        return sum;
    }
}
