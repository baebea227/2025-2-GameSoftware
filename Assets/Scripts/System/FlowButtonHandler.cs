using UnityEngine;

/// <summary>
/// UI ��ư�� ���� Manager.Spawn�� Manager.Build�� ȣ���ϴ� �ּ� ��� �ڵ鷯.
/// �������̳� ������ ���ڷ� ���� �ʰ�, SpawnManager�� BuildManager�� ���� ������ ����Ѵ�.
/// </summary>
public class FlowButtonHandler : MonoBehaviour
{
    // �ʿ��ϴٸ� �⺻ ���� ��ġ�� ũ�⸦ ������ �� �ֽ��ϴ�.
    [SerializeField] private SpawnData spawnData;
    [SerializeField] private GameObject build;
    /// <summary>
    /// ���� ��ư �̺�Ʈ�� ������ �Լ�.
    /// SpawnManager ������ SpawnData�� �̿��� ������ �����Ѵ�.
    /// </summary>
    public void OnSpawnButton()
    {
        // �Ű����� ���� ȣ���ϸ� SpawnManager�� spawnData�� ����� ������ ����
        Manager.Flow.SpawnEnemies(spawnData);
    }
}
