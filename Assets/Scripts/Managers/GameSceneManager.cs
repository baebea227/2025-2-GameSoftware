using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneManager
{
    // 씬 이름들 (빌드 세팅에 등록된 이름과 일치해야 함)
    public string MapSceneName = "MapScene";
    public string BattleSceneName = "SampleScene";
    public string StoreSceneName = "StoreScene";
    public string RestSceneName = "RestScene";
    public string RandomEventSceneName = "RandomEventScene";
    public string BossSceneName = "BossScene";

    // 페이드용 (선택)
    private CanvasGroup _fadeCanvas;
    private float _fadeDuration = 0.5f;
    private bool _isTransitioning = false;

    public Action OnMainSceneReady;

    // 외부에서 페이드용 캔버스를 넘겨줄 때 사용
    public void SetFadeCanvas(CanvasGroup canvasGroup, float duration = 0.25f)
    {
        _fadeCanvas = canvasGroup;
        _fadeDuration = duration;

        if (_fadeCanvas != null)
            _fadeCanvas.alpha = 0f;
    }

    // -------------------- 기본 API --------------------

    // 원하는 씬 이름으로 이동
    public void LoadScene(string sceneName)
    {
        if (_isTransitioning) return;
        Manager.Instance.StartCoroutine(LoadSceneRoutine(sceneName));
    }

    // 현재 씬 다시 로드
    public void ReloadCurrentScene()
    {
        string current = SceneManager.GetActiveScene().name;
        LoadScene(current);
    }

    // 노드 타입에 따라 알맞은 씬으로 이동
    public void LoadSceneForNode(NodeType nodeType)
    {
        string target = MapSceneName;

        switch (nodeType)
        {
            case NodeType.Start:
                target = MapSceneName;
                break;
            case NodeType.Store:
                target = StoreSceneName;
                break;
            case NodeType.RandomEvent:
                target = RandomEventSceneName;
                break;
            case NodeType.Rest:
                target = RestSceneName;
                break;
            case NodeType.Boss:
                target = BossSceneName;
                break;
        }

        LoadScene(target);
    }

    // -------------------- 내부 구현 --------------------

    private IEnumerator LoadSceneRoutine(string sceneName)
    {
        _isTransitioning = true;

        // 1) 페이드 아웃
        if (_fadeCanvas != null && _fadeDuration > 0f)
            yield return Fade(0f, 1f);

        // 2) 비동기 씬 로드
        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        while (!op.isDone)
        {
            yield return null;
        }

        // 3) 페이드 인
        if (_fadeCanvas != null && _fadeDuration > 0f)
            yield return Fade(1f, 0f);

        _isTransitioning = false;

        if (OnMainSceneReady != null)
        {
            yield return new WaitForSeconds(1f);
            OnMainSceneReady?.Invoke();
        }
    }

    private IEnumerator Fade(float from, float to)
    {
        float elapsed = 0f;

        // TimeScale 0이어도 동작하게 unscaledDeltaTime 사용
        while (elapsed < _fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / _fadeDuration);
            float a = Mathf.Lerp(from, to, t);

            if (_fadeCanvas != null)
                _fadeCanvas.alpha = a;

            yield return null;
        }

        if (_fadeCanvas != null)
            _fadeCanvas.alpha = to;
    }
}
