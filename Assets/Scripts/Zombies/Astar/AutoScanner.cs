using System.Collections;
using UnityEngine;
using Pathfinding;

public class AutoScanner : MonoBehaviour
{
    void Start()
    {
        BuildUIButtonBinder.OnBattleStart += HandleBattleStart;
    }

    private void HandleBattleStart()
    {
        RescanSync();
    }


    public void RescanSync(NavGraph[] targetGraphs = null)
    {
        if (AstarPath.active == null)
        {
            Debug.LogError("[A*] AstarPath.active 없음");
            return;
        }

        // 그래프 업데이트 잠금 (스레드 충돌 방지)
        var lockHandle = AstarPath.active.PausePathfinding();
        AstarPath.active.Scan(targetGraphs);
        lockHandle.Release();

        Debug.Log("[A*] Sync Scan 완료");
    }
}
