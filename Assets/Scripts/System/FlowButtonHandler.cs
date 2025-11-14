using UnityEngine;

/// <summary>
/// UI 버튼을 통해 Manager.Spawn과 Manager.Build를 호출하는 최소 기능 핸들러.
/// 프리팹이나 수량을 인자로 받지 않고, SpawnManager와 BuildManager의 내부 설정을 사용한다.
/// </summary>
public class FlowButtonHandler : MonoBehaviour
{
    // 필요하다면 기본 빌드 위치와 크기를 지정할 수 있습니다.
    [SerializeField] private SpawnData spawnData;
    [SerializeField] private GameObject build;
    /// <summary>
    /// 스폰 버튼 이벤트에 연결할 함수.
    /// SpawnManager 내부의 SpawnData를 이용해 스폰을 실행한다.
    /// </summary>
    public void OnSpawnButton()
    {
        // 매개변수 없이 호출하면 SpawnManager의 spawnData에 저장된 정보로 스폰
        Manager.Flow.SpawnEnemies(spawnData);
    }

    /// <summary>
    /// 빌드 버튼 이벤트에 연결할 함수.
    /// BuildManager 내부에서 관리하는 기본 건물 정보를 사용해 건설 모드를 시작한다.
    /// 필요한 경우 위치와 크기만 전달한다.
    /// </summary>
    public void OnBuildButton()
    {
        // BuildManager가 내부적으로 어떤 건물을 배치할지 알고 있다고 가정하고 호출
        // 위치와 크기는 상황에 맞게 전달하거나, BuildManager가 알아서 처리하도록 수정할 수 있습니다.
        Manager.Flow.EnterBuildMode(build);
    }
}
