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
    public string BossSceneName = "BossScene";

    // 페이드 관련
    private CanvasGroup _fadeCanvas;
    private float _fadeDuration = 0.5f;
    private bool _isTransitioning = false;
    private bool _fadeCreated = false;
    private bool _pendingFadeIn = false;   // 씬 로드 후 페이드 인 해야 함을 표시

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

        _fadeCanvas.gameObject.SetActive(true);
        _fadeCanvas.alpha = 0f;

        Debug.Log($"[Scene] FadeOut 시작 → {sceneName}");

        if (_fadeDuration > 0f)
            yield return Fade(0f, 1f);   // 화면 어둡게

        // 씬 로드 후에 페이드 인 해야 한다는 표시
        _pendingFadeIn = true;

        Debug.Log($"[Scene] LoadSceneAsync({sceneName})");
        SceneManager.LoadSceneAsync(sceneName);

        // 여기서 코루틴 종료. 페이드 인은 OnSceneLoaded에서 따로 실행.
    }

    // 2단계: 씬 로드가 실제로 끝났을 때 자동 호출
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!_pendingFadeIn)
            return;  // 우리가 요청한 전환이 아닌 경우 무시

        Debug.Log($"[Scene] OnSceneLoaded({scene.name}) → FadeIn 준비");

        _pendingFadeIn = false;

        EnsureFadeCanvas();
        _fadeCanvas.gameObject.SetActive(true);
        _fadeCanvas.alpha = 1f;  // 까맣게 덮인 상태에서 시작

        Manager.Instance.StartCoroutine(FadeInRoutine());
    }

    private IEnumerator FadeInRoutine()
    {
        Debug.Log("[Scene] FadeIn 시작");

        if (_fadeDuration > 0f)
            yield return Fade(1f, 0f);   // 화면 밝게

        _isTransitioning = false;

        Debug.Log("[Scene] FadeIn 완료");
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

            if (_fadeCanvas != null)
            {
                _fadeCanvas.alpha = a;
                _fadeCanvas.blocksRaycasts = a > 0.01f;
            }

            yield return null;
        }

        if (_fadeCanvas != null)
        {
            _fadeCanvas.alpha = to;
            _fadeCanvas.blocksRaycasts = to > 0.01f;
        }
    }

    // 페이드용 CanvasGroup을 최초 1회 생성 + DontDestroyOnLoad
    private void EnsureFadeCanvas()
    {
        if (_fadeCanvas != null) return;

        // 이미 만들어진 게 있으면 재사용
        if (_fadeCreated)
        {
            var found = GameObject.Find("GlobalFadeCanvas");
            if (found != null)
            {
                _fadeCanvas = found.GetComponent<CanvasGroup>();
                if (_fadeCanvas != null) return;
            }
        }

        // 새로 생성
        var root = new GameObject("GlobalFadeCanvas");

        var canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999; // 항상 최상단

        root.AddComponent<CanvasScaler>();
        root.AddComponent<GraphicRaycaster>();

        var cg = root.AddComponent<CanvasGroup>();
        cg.alpha = 0f;
        cg.blocksRaycasts = false;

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

        _fadeCanvas = cg;
        _fadeCreated = true;
    }
}
