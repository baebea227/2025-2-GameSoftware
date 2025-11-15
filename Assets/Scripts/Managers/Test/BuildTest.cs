using UnityEngine;

// 빌드 테스트용 스크립트
public class TestBuildActions : MonoBehaviour
{
    public GameObject building; // 배치할 건물 데이터

    // 빌드 모드 진입
    public void StartBuild()
    {
        Manager.Build.Begin(building, new Vector2(0f, 0f), new Vector2(50f, 30f));
    }
}
