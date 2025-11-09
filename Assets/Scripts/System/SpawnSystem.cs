using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField]
    private SpawnData spawnData;  // ScriptableObject 참조

    public void SpawnStart()
    {
        if (spawnData != null)
        {
            StartCoroutine(SpawnCoroutine());
        }
        else
        {
            Debug.LogWarning("SpawnManager: SpawnData가 설정되지 않았습니다.");
        }
    }

    private IEnumerator SpawnCoroutine()
    {
        // 유효성 검사
        if (spawnData.enemyPrefab == null || spawnData.enemyCount <= 0)
            yield break;

        // 한 마리당 간격 계산
        float interval = 0f;
        if (spawnData.enemyCount > 1 && spawnData.totalSpawnTime > 0f)
            interval = spawnData.totalSpawnTime / spawnData.enemyCount;

        // enemyCount만큼 반복하여 소환
        for (int i = 0; i < spawnData.enemyCount; i++)
        {
            SpawnEnemyAtHorizon();
            if (interval > 0f)
                yield return new WaitForSeconds(interval);
            else
                yield return null; // 총 시간이 0이면 바로 다음 소환
        }
    }

    private void SpawnEnemyAtHorizon()
    {
        // -1 또는 +1 중 하나를 랜덤하게 선택
        int direction = Random.Range(0, 2) == 0 ? -1 : 1;

        // 방향에 따라 x 좌표를 -10 또는 10으로 설정
        float x = 10f * direction;
        float y = Random.Range(-4, 4);

        // 스폰 위치 설정 (2D 기준)
        Vector3 spawnPosition = new Vector3(x, y, 0f);

        // 적 소환
        Manager.Pool.Spawn(spawnData.enemyPrefab, spawnPosition, Quaternion.identity);
    }

    // 반지름 r의 원 둘레에 적을 소환
    private void SpawnEnemyAtCircle(float radius)
    {
        // 랜덤 각도(라디안)
        float angle = Random.Range(0f, Mathf.PI * 2f);

        // 원 둘레 상의 좌표 계산 (2D 기준: X-Y)
        float x = Mathf.Cos(angle) * radius;
        float y = Mathf.Sin(angle) * radius;

        // 3D 게임이라면 Vector3(x, 0, y)로 수정
        Vector3 spawnPosition = new Vector3(x, y, 0f);

        Manager.Pool.Spawn(spawnData.enemyPrefab, spawnPosition, Quaternion.identity);
    }
}
