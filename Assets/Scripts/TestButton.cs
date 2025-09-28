using UnityEngine;
using UnityEngine.Events;

public class TestButton : MonoBehaviour
{
    [Header("Inspector Button으로 실행할 이벤트")]
    public UnityEvent OnTest;

    // 에디터/플레이 공통 진입점
    public void Run()
    {
        // 여기서 사전 체크/로그 삽입 가능
        OnTest?.Invoke();
    }
}
