using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class FlowManager
{
    public int level = 1;

    private int remainingEnemies = 0;
    private bool waveSpawnFinished = false;
    private bool battleActive = false;
    private NodeType nextNode = NodeType.Store;

    // 전투가 끝났을 때 외부(UI, 보상 시스템 등)가 구독할 수 있는 이벤트
    public static event Action OnBattleEnd;

    // 보상 창 확인 이후 발생
    public static event Action OnMainSceneEnd;

    public static event Action OnStartNewGame;

    public void StartNewGame()
    {
        OnStartNewGame?.Invoke();
        level = 1;
    }

    public void SpawnEnemies()
    {
        SpawnData data = LoadSpawnData(level);
        if (data == null)
        {
            Debug.LogWarning("FlowManager: SpawnData is null.");
            return;
        }

        // 1) 웨이브 시간, 총 적 수 계산
        float waveDuration = data.GetWaveDuration();
        int totalEnemies = data.GetTotalEnemyCount();

        remainingEnemies = totalEnemies;
        waveSpawnFinished = false;
        battleActive = true;

        // 실제 스폰 시작
        Manager.Spawn.SpawnStart(data);

        // 웨이브 끝 + 남은 적 0을 기다리는 코루틴 시작
        Manager.Instance.StartCoroutine(BattleCoroutine(waveDuration));
    }

    private SpawnData LoadSpawnData(int level)
    {
        string folderPath = $"Waves/{level}";
        var datas = Resources.LoadAll<SpawnData>(folderPath);
        if (datas == null || datas.Length == 0)
        {
            Debug.LogWarning($"FlowManager: SpawnData not found in Resources/{folderPath}");
            return null;
        }
        return datas[0];
    }

    private IEnumerator BattleCoroutine(float waveDuration)
    {
        // 1) 웨이브에서 마지막 적이 스폰될 수 있는 시간까지 기다림
        if (waveDuration > 0f)
            yield return new WaitForSeconds(waveDuration);

        waveSpawnFinished = true;

        // 혹시 이미 여기서 적이 다 죽었으면 바로 끝낼 수 있음
        TryEndBattle();

        // 아직 남아 있으면 0이 될 때까지 기다리기
        while (battleActive && remainingEnemies > 0)
        {
            yield return null;
        }
    }

    public void CheckResult()
    {
        OnMainSceneEnd?.Invoke();
        level++;
    }

    private void TryEndBattle()
    {
        if (!battleActive) return;
        if (!waveSpawnFinished) return;
        if (remainingEnemies > 0) return;

        battleActive = false;

        Debug.Log("전투 종료! 모든 적이 쓰러졌다.");

        // 외부로 전투 종료 이벤트 발행
        OnBattleEnd?.Invoke();
    }

    // 👇 적이 죽을 때 호출하는 공개 정적 메서드
    //    (FlowManager 쪽에서 “전투 종료 로직 + 이벤트 발행”을 모두 소유)
    public void EnemyDied()
    {
        Manager.Flow.OnEnemyDiedInternal();
    }

    private void OnEnemyDiedInternal()
    {
        if (!battleActive) return;

        remainingEnemies = Mathf.Max(remainingEnemies - 1, 0);
        TryEndBattle();
    }

    public void SetNextNode(NodeType node)
    {
        nextNode = node;
    }

    public void GotoNextNode()
    {
        OnMainSceneEnd?.Invoke();
        Manager.Instance.StartCoroutine(WaitAndNextScene());
    }

    private IEnumerator WaitAndNextScene()
    {
        yield return new WaitForSeconds(5f);
        Manager.Scene.LoadSceneForNode(nextNode);
    }

    public int GetCurrentLevel()
    {
        return level;
    }
}
