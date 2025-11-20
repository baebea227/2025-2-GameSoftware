using System.Collections;
using UnityEngine;

public class SpawnManager
{
    // 스폰 시작
    public void SpawnStart(SpawnData spawnData)
    {
        if (spawnData == null || spawnData.spawnData == null || spawnData.spawnData.Count == 0)
        {
            Debug.LogWarning("SpawnManager: SpawnData가 비어있습니다.");
            return;
        }

        Manager.Instance.StartCoroutine(SpawnCoroutine(spawnData));
    }

    private IEnumerator SpawnCoroutine(SpawnData spawnData)
    {
        // SpawnData.spawnData 리스트를 순서대로 처리
        foreach (var element in spawnData.spawnData)
        {
            // 방어 코드
            if (element == null || element.enemyPrefab == null || element.enemyCount <= 0)
                continue;

            // 이 Element 시작 전 대기 시간 (latency)
            if (element.latency > 0f)
                yield return new WaitForSeconds(element.latency);

            // 한 마리당 간격 계산
            float interval = 0f;
            if (element.enemyCount > 1 && element.totalSpawnTime > 0f)
                interval = element.totalSpawnTime / element.enemyCount;

            // enemyCount 만큼 스폰
            for (int i = 0; i < element.enemyCount; i++)
            {
                SpawnEnemyAtHorizon(element.enemyPrefab);

                if (interval > 0f)
                    yield return new WaitForSeconds(interval);
                else
                    yield return null; // 총 시간이 0이면 바로 다음 소환
            }
        }
    }

    private void SpawnEnemyAtHorizon(GameObject enemy)
    {
        // -1 또는 +1 중 하나를 랜덤하게 선택
        int direction = Random.Range(0, 2) == 0 ? -1 : 1;

        // 방향에 따라 x 좌표를 -10 또는 10으로 설정
        float x = 10f * direction;
        float y = Random.Range(-4f, 4f);

        // 스폰 위치 설정 (2D 기준)
        Vector3 spawnPosition = new Vector3(x, y, 0f);

        // 적 소환 (오브젝트 풀 사용)
        Manager.Pool.Spawn(enemy, spawnPosition, Quaternion.identity);
    }
}
