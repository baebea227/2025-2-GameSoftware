using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 대상 오브젝트 위에 표시되는 체력바를 생성하고 갱신하며 제거하는 유틸리티입니다.
/// 검은 테두리와 빨간 내부를 가진 기본 프리팹을 동적으로 생성하며,
/// 전역 Static 메서드로 체력바 인스턴스를 만들어 각 오브젝트가 독립적으로 관리할 수 있습니다.
/// 
/// 사용 예:
///   // 체력바 생성 (this는 MonoBehaviour, 예: Enemy, Player)
///   var bar = HPBar.makeHPBar(this, maxHP: 100f, currentHP: 100f, offset: new Vector3(0, 1f, 0));
/// 
///   // 체력 갱신
///   bar.updateHPBar(currentHP);
/// 
///   // 체력바 제거
///   bar.removeHPBar();
/// 
/// offset은 오브젝트 위치에서 체력바를 어느 정도 위에 띄울지 결정합니다. 기본값은 (0,1,0)입니다.
/// </summary>
public static class HPBar
{
    // UI 루트 (@UIRoot). ScreenSpaceOverlay 캔버스가 붙습니다.
    static Transform _uiRoot;

    // 사용자 지정 프리팹 (optional)
    static GameObject _customPrefab;

    // 기본 프리팹 캐시
    static GameObject _defaultPrefab;

    /// <summary>
    /// 사용자 정의 프리팹을 설정합니다. 프리팹은 Image 컴포넌트와 fillAmount를 변경할 Image 자식을 가져야 합니다.
    /// </summary>
    public static void SetPrefab(GameObject prefab)
    {
        _customPrefab = prefab;
    }

    /// <summary>
    /// 대상 컴포넌트와 체력 정보를 받아 체력바를 생성합니다. 생성된 HPBarInstance는 해당 오브젝트를 따라다니며 관리됩니다.
    /// </summary>
    /// <param name="owner">체력바가 따라갈 오브젝트를 가진 컴포넌트 (예: MonoBehaviour)</param>
    /// <param name="maxHP">최대 체력</param>
    /// <param name="currentHP">현재 체력</param>
    /// <param name="offset">오브젝트 위치에 더해질 오프셋 (생략 시 (0,1))</param>
    /// <returns>체력바 인스턴스</returns>
    public static HPBarInstance makeHPBar(Component owner, float maxHP, float currentHP, Vector2? offset = null)
    {
        if (owner == null)
        {
            Debug.LogError("HPBar.makeHPBar: owner는 null일 수 없습니다.");
            return null;
        }
        EnsureRoot();
        var prefab = _customPrefab != null ? _customPrefab : EnsureDefaultPrefab();
        var barObj = Object.Instantiate(prefab);
        barObj.transform.SetParent(_uiRoot, false);
        barObj.SetActive(true);

        // fillAmount를 제어할 Image 찾기
        Image fill = null;
        var fillTransform = barObj.transform.Find("Fill");
        if (fillTransform != null)
        {
            fill = fillTransform.GetComponent<Image>();
        }
        if (fill == null)
        {
            var images = barObj.GetComponentsInChildren<Image>();
            foreach (var img in images)
            {
                if (img.transform != barObj.transform)
                {
                    fill = img;
                    break;
                }
            }
        }

        // Follow 스크립트 설정
        var follow = barObj.GetComponent<HPBarFollow>();
        if (follow == null)
        {
            follow = barObj.AddComponent<HPBarFollow>();
        }
        follow.Target = owner.transform;
        Vector2 realOffset = offset ?? new Vector2(0f, 1f);
        follow.Offset = new Vector3(realOffset.x, realOffset.y, 0f);
        follow.Camera = Camera.main;

        // HPBarInstance 생성
        var instance = new HPBarInstance(barObj, fill, maxHP);
        instance.updateHPBar(currentHP);
        return instance;
    }

    /// <summary>
    /// offset을 생략하여 기본값 (0,1,0)을 사용하는 오버로드.
    /// </summary>
    public static HPBarInstance makeHPBar(Component owner, float maxHP, float currentHP)
    {
        return makeHPBar(owner, maxHP, currentHP, new Vector3(0f, 1f, 0f));
    }

    // UI 루트를 찾거나 생성합니다.
    static void EnsureRoot()
    {
        if (_uiRoot != null) return;
        var rootObj = GameObject.Find("@UIRoot");
        if (rootObj == null)
        {
            rootObj = new GameObject("@UIRoot");
            var canvas = rootObj.AddComponent<Canvas>();
            // 2D UI에서는 ScreenSpaceOverlay 모드를 사용하여 화면 좌표로 배치합니다.
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            // UI 입력을 받지 않을 경우 GraphicRaycaster 제거 가능
            var raycaster = rootObj.GetComponent<UnityEngine.UI.GraphicRaycaster>();
            if (raycaster != null)
            {
                Object.Destroy(raycaster);
            }
            Object.DontDestroyOnLoad(rootObj);
        }
        _uiRoot = rootObj.transform;
    }

    // 기본 프리팹을 필요 시 생성합니다 (검은 테두리 + 빨간 내부).
    static GameObject EnsureDefaultPrefab()
    {
        if (_defaultPrefab != null) return _defaultPrefab;

        // 1x1 흰색 텍스처를 만들어 Sprite로 사용
        var tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        var sprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));

        var root = new GameObject("HPBarPrefab");
        root.SetActive(false);
        var rect = root.AddComponent<RectTransform>();
        // UI 환경에서는 픽셀 단위로 크기를 지정합니다. 기본 크기 100x16 픽셀.
        rect.sizeDelta = new Vector2(100f, 16f);
        var borderImage = root.AddComponent<Image>();
        borderImage.sprite = sprite;
        borderImage.type = Image.Type.Sliced;
        borderImage.color = Color.black;

        // Fill 객체
        var fillGO = new GameObject("Fill");
        fillGO.transform.SetParent(root.transform, false);
        var fillRect = fillGO.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        // 테두리 두께를 픽셀 단위로 설정합니다 (예: 2px).
        const float border = 2f;
        fillRect.offsetMin = new Vector2(border, border);
        fillRect.offsetMax = new Vector2(-border, -border);
        var fillImage = fillGO.AddComponent<Image>();
        fillImage.sprite = sprite;
        fillImage.type = Image.Type.Filled;
        fillImage.fillMethod = Image.FillMethod.Horizontal;
        fillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
        fillImage.color = Color.red;
        fillImage.fillAmount = 1f;

        _defaultPrefab = root;
        return _defaultPrefab;
    }
}

/// <summary>
/// 체력바 인스턴스를 관리하는 클래스입니다. 각 오브젝트는 자신의 HPBarInstance를 통해 체력바를 갱신하거나 제거할 수 있습니다.
/// </summary>
public class HPBarInstance
{
    GameObject _barObject;
    Image _fillImage;
    float _maxHP;

    public HPBarInstance(GameObject barObject, Image fillImage, float maxHP)
    {
        _barObject = barObject;
        _fillImage = fillImage;
        _maxHP = maxHP;
        SceneManager.sceneLoaded += deactivateHPBar;
    }

    /// <summary>
    /// 현재 체력을 받아 게이지를 갱신합니다.
    /// </summary>
    public void updateHPBar(float currentHP)
    {
        if (_fillImage == null) return;
        if (_maxHP <= 0f) return;
        float ratio = Mathf.Clamp01(currentHP / _maxHP);
        _fillImage.fillAmount = ratio;
    }

    private void deactivateHPBar(Scene s, LoadSceneMode l)
    {
        removeHPBar();
    }

    /// <summary>
    /// 체력바를 제거합니다. 더 이상 업데이트되지 않으며 오브젝트가 파괴됩니다.
    /// </summary>
    public void removeHPBar()
    {
        if (_barObject != null)
        {
            Object.Destroy(_barObject);
            _barObject = null;
            _fillImage = null;
        }
    }
}

/// <summary>
/// 체력바가 대상 트랜스폼을 따라다니도록 해주는 스크립트입니다.
/// </summary>
public class HPBarFollow : MonoBehaviour
{
    /// <summary>
    /// 따라다닐 대상
    /// </summary>
    public Transform Target;

    /// <summary>
    /// 대상 위치에 더해질 오프셋
    /// </summary>
    public Vector3 Offset;

    /// <summary>
    /// 월드 좌표를 화면 좌표로 변환할 카메라
    /// </summary>
    public Camera Camera;

    private void Start()
    {
        Follow();
    }

    void LateUpdate()
    {
        Follow();
    }

    private void Follow()
    {
        if (Target == null) return;
        // UI 상에서 위치를 업데이트: 월드 좌표를 화면 좌표로 변환
        if (Camera != null)
        {
            Vector3 screenPos = Camera.WorldToScreenPoint(Target.position + Offset);
            transform.position = screenPos;
        }
        else
        {
            // 카메라가 없으면 월드 위치를 그대로 사용 (비추천)
            transform.position = Target.position + Offset;
        }
    }
}
