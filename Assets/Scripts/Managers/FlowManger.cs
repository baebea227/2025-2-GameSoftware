using UnityEngine;

/// <summary>
/// ���� �帧�� �����ϴ� �Ŵ���.
/// SpawnManager�� BuildManager�� ���������� ȣ���Ͽ�
/// ���� �����ϰ� �Ǽ� ��带 �����ϰ� ������ �� �ֵ��� �����ش�.
/// </summary>
public class FlowManager
{
    // �⺻ ���� ��ġ�� ũ��. �ʿ信 ���� ���� ����.
    [SerializeField] private Vector2 defaultBuildPos = Vector2.zero;
    [SerializeField] private Vector2 defaultBuildSize = new Vector2(50f, 30f);

    /// <summary>
    /// �̹� ������� SpawnData�� �޾� �� ������ �����մϴ�.
    /// </summary>
    public void SpawnEnemies(SpawnData data)
    {
        if (data == null)
        {
            Debug.LogWarning("FlowManager: ���޵� SpawnData�� null�Դϴ�.");
            return;
        }

        Manager.Spawn.SpawnStart(data);
    }

    /// <summary>
    /// �� ������, ����, ��ü ���� �ð��� �޾� ��Ÿ�� SpawnData�� ������ �� ������ �����մϴ�.
    /// </summary>
    public void SpawnEnemies(GameObject enemyPrefab, int enemyCount, float totalSpawnTime)
    {
        if (enemyPrefab == null || enemyCount <= 0)
        {
            Debug.LogWarning("FlowManager: ��ȿ���� ���� �� ������ �Ǵ� �����Դϴ�.");
            return;
        }

        SpawnData runtimeData = ScriptableObject.CreateInstance<SpawnData>();
        runtimeData.enemyPrefab = enemyPrefab;
        runtimeData.enemyCount = enemyCount;
        runtimeData.totalSpawnTime = totalSpawnTime;

        Manager.Spawn.SpawnStart(runtimeData);
    }
}
