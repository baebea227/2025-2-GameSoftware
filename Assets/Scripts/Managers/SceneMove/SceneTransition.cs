using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneTransition : MonoBehaviour
{
    [SerializeField] private float fadeDuration = 0.5f;

    private CanvasGroup _fadeCanvas;
    private bool _isTransitioning;

    public Action OnSceneReady;  // 씬 전환 + 페이드인 끝났을 때

    void Awake()
    {
        // Manager에 붙어 있을 것이므로, Manager가 DontDestroyOnLoad이면 같이 유지됨
        EnsureFadeCanvas();

        // 씬 로드 감지
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public bool CanStartTransition => !_isTransitioning;

    public void FadeAndLoadScene(string sceneName)
    {
        if (_isTransitioning) return;
        StartCoroutine(FadeOutAndLoadRoutine(sceneName));
    }

    public void FadeAndReloadCurrentScene()
    {
        if (_isTransitioning) return;
        string current = SceneManager.GetActiveScene().name;
        StartCoroutine(FadeOutAndLoadRoutine(current));
    }

    private IEnumerator FadeOutAndLoadRoutine(string sceneName)
    {
        _isTransitioning = true;

        EnsureFadeCanvas();
        _fadeCanvas.gameObject.SetActive(true);
        _fadeCanvas.alpha = 0f;

        // 1) 페이드 아웃 (0 → 1)
        yield return Fade(0f, 1f);

        // 2) 씬 로드 (비동기)
        SceneManager.LoadSceneAsync(sceneName);
        // 여기서 코루틴은 끝. 씬 로드 완료 후 OnSceneLoaded에서 페이드 인 실행
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 트랜지션 중이 아닐 때는 무시 (직접 LoadScene 쓴 경우 등)
        if (!_isTransitioning)
            return;

        EnsureFadeCanvas();

        // 새 씬 기준으로도 계속 보이게
        _fadeCanvas.gameObject.SetActive(true);
        _fadeCanvas.alpha = 1f;
        _fadeCanvas.blocksRaycasts = true;

        // 새 씬에서 페이드 인
        StartCoroutine(FadeInAndFinish());
    }

    private IEnumerator FadeInAndFinish()
    {
        yield return Fade(1f, 0f);

        _isTransitioning = false;
        OnSceneReady?.Invoke();
    }

    private IEnumerator Fade(float from, float to)
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);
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

    private void EnsureFadeCanvas()
    {
        if (_fadeCanvas != null) return;

        // 혹시 이미 만들어져 있으면 찾아서 재사용
        var existing = GameObject.Find("GlobalFadeCanvas");
        if (existing != null)
        {
            _fadeCanvas = existing.GetComponent<CanvasGroup>();
            if (_fadeCanvas != null) return;
        }

        // 새로 생성
        var root = new GameObject("GlobalFadeCanvas");

        var canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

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

        // Manager가 DontDestroyOnLoad라면, Manager 하위에 붙이는 게 더 깔끔한데
        // 여기서는 루트로 생성했으니 이 오브젝트만 DontDestroyOnLoad
        DontDestroyOnLoad(root);

        _fadeCanvas = cg;
    }
}
