using UnityEngine;

/// <summary>
/// 게임 흐름을 제어하는 매니저.
/// SpawnManager와 BuildManager를 내부적으로 호출하여
/// 적을 스폰하고 건설 모드를 간편하게 시작할 수 있도록 도와준다.
/// </summary>
public class FlowManager
{
    // 기본 빌드 위치와 크기. 필요에 따라 수정 가능.
    [SerializeField] private Vector2 defaultBuildPos = Vector2.zero;
    [SerializeField] private Vector2 defaultBuildSize = new Vector2(50f, 30f);

    /// <summary>
    /// 이미 만들어진 SpawnData를 받아 적 스폰을 시작합니다.
    /// </summary>
    public void SpawnEnemies(SpawnData data)
    {
        if (data == null)
        {
            Debug.LogWarning("FlowManager: 전달된 SpawnData가 null입니다.");
            return;
        }

        Manager.Spawn.SpawnStart(data);
    }

    /// <summary>
    /// 적 프리팹, 수량, 전체 스폰 시간을 받아 런타임 SpawnData를 생성한 뒤 스폰을 시작합니다.
    /// </summary>
    public void SpawnEnemies(GameObject enemyPrefab, int enemyCount, float totalSpawnTime)
    {
        if (enemyPrefab == null || enemyCount <= 0)
        {
            Debug.LogWarning("FlowManager: 유효하지 않은 적 프리팹 또는 수량입니다.");
            return;
        }

        SpawnData runtimeData = ScriptableObject.CreateInstance<SpawnData>();
        runtimeData.enemyPrefab = enemyPrefab;
        runtimeData.enemyCount = enemyCount;
        runtimeData.totalSpawnTime = totalSpawnTime;

        Manager.Spawn.SpawnStart(runtimeData);
    }

    /// <summary>
    /// 기본 위치와 크기로 건설 모드에 진입합니다.
    /// </summary>
    public void EnterBuildMode(GameObject buildingPrefab)
    {
        EnterBuildMode(buildingPrefab, defaultBuildPos, defaultBuildSize);
    }

    /// <summary>
    /// 원하는 위치와 크기를 지정하여 건설 모드에 진입합니다.
    /// </summary>
    public void EnterBuildMode(GameObject buildingPrefab, Vector2 position, Vector2 size)
    {
        if (buildingPrefab == null)
        {
            Debug.LogWarning("FlowManager: buildingPrefab이 null입니다.");
            return;
        }

        Manager.Build.Begin(buildingPrefab, position, size);
    }
}
