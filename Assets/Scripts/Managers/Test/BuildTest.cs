using UnityEngine;

// 빌드 테스트용 스크립트
public class TestBuildActions : MonoBehaviour
{
    public PlaceableBuildingData building; // 배치할 건물 데이터

    // 빌드 모드 진입
    public void StartBuild()
    {
        Manager.Build.EnterBuildMode(building);
    }

    // 제거 모드 진입
    public void StartRemove()
    {
        Manager.Build.EnterRemoveMode();
    }

    // 이동 모드 진입
    public void StartMove()
    {
        Manager.Build.EnterMoveMode();
    }
}
