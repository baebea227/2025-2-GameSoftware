using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameSceneManager
{
    // 씬 이름들 (빌드 세팅에 등록된 이름과 일치해야 함)
    public string MapSceneName = "MapScene";
    public string BattleSceneName = "SampleScene";
    public string StoreSceneName = "ShopScene";
    public string RestSceneName = "RestScene";
    public string UpgradeSceneName = "UpgradeScene";
    public string RandomEventSceneName = "RandomEventScene";
    public string BossSceneName = "VictoryScene";

    // 페이드 관련
    private CanvasGroup _fadeCanvasGroup;
    private Canvas _fadeCanvas;
    private float _fadeDuration = 0.5f;
    private bool _isTransitioning = false;
    private bool _pendingFadeIn = false;
    private bool _fadeCreated = false;

    public static Action OnMainSceneReady;

    public GameSceneManager()
    {
        // 씬이 바뀔 때마다 자동으로 호출됨
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // -------------------- 밖에서 쓰는 API --------------------

    // 원하는 씬 이름으로 이동
    public void LoadScene(string sceneName)
    {
        if (_isTransitioning) return;
        Manager.Instance.StartCoroutine(LoadSceneRoutine(sceneName));
    }

    public void LoadGameOverScene()
    {
        LoadScene("GameOverScene");
    }

    // 현재 씬 다시 로드
    public void ReloadCurrentScene()
    {
        string current = SceneManager.GetActiveScene().name;
        LoadScene(current);
    }

    public void LoadBattleScene()
    {
        LoadScene(BattleSceneName);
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
            case NodeType.Upgrade:
                target = UpgradeSceneName;
                break;
            case NodeType.RandomEvent:
                {
                    string[] candidates = { StoreSceneName, UpgradeSceneName, RestSceneName };
                    int idx = UnityEngine.Random.Range(0, candidates.Length);
                    target = candidates[idx];
                }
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

    // 1단계: 페이드 아웃 + 씬 로드 요청만 담당 (페이드 인은 sceneLoaded에서)
    private IEnumerator LoadSceneRoutine(string sceneName)
    {
        _isTransitioning = true;

        EnsureFadeCanvas();
        RaiseFadeCanvasToTop(); // 🔥 항상 최상단으로

        _fadeCanvasGroup.gameObject.SetActive(true);
        _fadeCanvasGroup.alpha = 0f;

        if (_fadeDuration > 0f)
            yield return Fade(0f, 1f);   // 화면 어둡게

        _pendingFadeIn = true;

        Manager.Pool.DeactivateAll();
        SceneManager.LoadSceneAsync(sceneName);
        // 여기서 코루틴 종료, FadeIn은 OnSceneLoaded에서 처리
    }

    // 2단계: 새 씬 로딩 완료 → 자동 FadeIn
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!_pendingFadeIn)
            return; // 우리가 요청한 전환이 아니면 무시

        _pendingFadeIn = false;

        EnsureFadeCanvas();
        RaiseFadeCanvasToTop(); // 🔥 새 씬에서도 다시 한 번 최상단 보장

        _fadeCanvasGroup.gameObject.SetActive(true);
        _fadeCanvasGroup.alpha = 1f;   // 까맣게 덮인 상태에서 시작

        Manager.Instance.StartCoroutine(FadeInRoutine());

        Manager.Instance.StartCoroutine(InvokeMainReadyDelayed());
    }

    private IEnumerator InvokeMainReadyDelayed()
    {
        yield return new WaitForSeconds(1f);

        OnMainSceneReady?.Invoke();
    }


    private IEnumerator FadeInRoutine()
    {
        if (_fadeDuration > 0f)
            yield return Fade(1f, 0f);   // 화면 서서히 밝게

        _isTransitioning = false;
    }

    // 공통 페이드 함수
    private IEnumerator Fade(float from, float to)
    {
        float elapsed = 0f;

        while (elapsed < _fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / _fadeDuration);
            float a = Mathf.Lerp(from, to, t);

            if (_fadeCanvasGroup != null)
            {
                _fadeCanvasGroup.alpha = a;
                _fadeCanvasGroup.blocksRaycasts = a > 0.01f;
            }

            yield return null;
        }

        if (_fadeCanvasGroup != null)
        {
            _fadeCanvasGroup.alpha = to;
            _fadeCanvasGroup.blocksRaycasts = to > 0.01f;
        }
    }

    // 페이드용 CanvasGroup 생성 + DontDestroyOnLoad
    private void EnsureFadeCanvas()
    {
        if (_fadeCanvasGroup != null) return;

        if (_fadeCreated)
        {
            var found = GameObject.Find("GlobalFadeCanvas");
            if (found != null)
            {
                _fadeCanvasGroup = found.GetComponent<CanvasGroup>();
                _fadeCanvas = found.GetComponent<Canvas>();
                if (_fadeCanvasGroup != null && _fadeCanvas != null)
                    return;
            }
        }

        var root = new GameObject("GlobalFadeCanvas");

        // Manager 밑에 붙이면 정리 코드 영향 덜 받음
        if (Manager.Instance != null)
            root.transform.SetParent(Manager.Instance.transform, false);

        _fadeCanvas = root.AddComponent<Canvas>();
        _fadeCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        _fadeCanvas.overrideSorting = true; // 다른 Canvas 설정 무시

        root.AddComponent<CanvasScaler>();
        root.AddComponent<GraphicRaycaster>();

        _fadeCanvasGroup = root.AddComponent<CanvasGroup>();
        _fadeCanvasGroup.alpha = 0f;
        _fadeCanvasGroup.blocksRaycasts = false;

        var imgGO = new GameObject("FadeImage");
        imgGO.transform.SetParent(root.transform, false);
        var img = imgGO.AddComponent<Image>();
        img.color = Color.black;

        var rt = img.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        UnityEngine.Object.DontDestroyOnLoad(root);

        _fadeCreated = true;
    }

    // 🔥 모든 Canvas 중 “정말 마지막”에 그려지도록 정렬 순서 강제
    private void RaiseFadeCanvasToTop()
    {
        if (_fadeCanvas == null) return;

        var canvases = Resources.FindObjectsOfTypeAll<Canvas>();
        int maxOrder = int.MinValue;

        foreach (var c in canvases)
        {
            // 씬에 있는 UI들만 대상으로 (Editor 숨겨진 것 제외)
            if (!c.isRootCanvas) continue;
            if (!c.gameObject.scene.IsValid()) continue;

            if (c.sortingOrder > maxOrder)
                maxOrder = c.sortingOrder;
        }

        if (maxOrder < 0) maxOrder = 0;

        _fadeCanvas.overrideSorting = true;
        _fadeCanvas.sortingOrder = maxOrder + 1;
    }
}
