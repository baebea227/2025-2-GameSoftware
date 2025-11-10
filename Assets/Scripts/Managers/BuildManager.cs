using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 자유 배치형 2D 건물 설치 서비스 (New Input System)
/// - 설치 영역: Rect(값)만 사용(center, size)
/// - 겹침 금지: "isTrigger == false" Collider2D와 겹치면 불가
/// - MonoBehaviour 미사용. Manager가 Tick/Cancel 제어
/// </summary>
public sealed class BuildManager : IDisposable
{
    // ===== 기본 파라미터(필요시 세터로 조정 가능) =====
    Camera _camera;                       // null이면 내부에서 Camera.main 사용
    float _worldZ = 0f;                  // 포인터가 찍힐 월드 Z 평면 (기본 0)
    bool _keepPlacing = true;           // 배치 후 계속 모드
    float _skin = 0.01f;                 // 겹침 판정 여유(박스 축소)
    Color _validColor = new(0.2f, 1f, 0.2f, 0.8f);
    Color _invalidColor = new(1f, 0.3f, 0.3f, 0.8f);

    // ===== 배치 영역(Rect) =====
    Vector2 _rectCenter;
    Vector2 _rectHalf;

    // ===== 런타임 상태 =====
    public event Action<GameObject> OnPlaced;

    public bool IsPlacing => _isPlacing;
    public bool CanPlace => _canPlace;

    GameObject _prefab;
    GameObject _preview;
    BoxCollider2D _footprint;
    SpriteRenderer[] _previewSRs;
    Collider2D[] _previewCols;

    bool _isPlacing;
    bool _canPlace;

    readonly Collider2D[] _overlapCache = new Collider2D[64];
    readonly Vector3[] _boxWorldCorners = new Vector3[4];

    bool _hasLastTint;
    Color _lastTint;

    // ====== 공개 세터(선택) ======
    public void SetWorldZ(float z) => _worldZ = z;
    public void SetKeepPlacing(bool keep) => _keepPlacing = keep;
    public void SetColors(Color valid, Color invalid)
    { _validColor = valid; _invalidColor = invalid; }
    public void SetCamera(Camera cam) => _camera = cam;

    // ====== 핵심 API ======

    /// <summary>
    /// 배치 시작. (필수 파라미터만)
    /// </summary>
    /// <param name="prefab">배치할 프리팹</param>
    /// <param name="rectCenter">설치 가능 영역 중심(월드)</param>
    /// <param name="rectSize">설치 가능 영역 크기(월드)</param>
    public void Begin(GameObject prefab, Vector2 rectCenter, Vector2 rectSize)
    {
        Cancel();

        if (prefab == null)
        {
            Debug.LogError("[BuildManager] Begin 실패: prefab == null");
            return;
        }

        _rectCenter = rectCenter;
        _rectHalf = new Vector2(Mathf.Abs(rectSize.x), Mathf.Abs(rectSize.y)) * 0.5f;

        _prefab = prefab;
        _preview = UnityEngine.Object.Instantiate(_prefab);
        _preview.name = _prefab.name + "_Preview";

        // 프리뷰는 물리 간섭 제거: 콜라이더 비활성화
        _previewCols = _preview.GetComponentsInChildren<Collider2D>(true);
        if (_previewCols != null)
        {
            for (int i = 0; i < _previewCols.Length; i++)
                if (_previewCols[i] != null) _previewCols[i].enabled = false;
        }

        _footprint = FindFootprint(_preview);
        if (_footprint == null)
        {
            Debug.LogError("[BuildManager] BoxCollider2D footprint가 필요합니다.");
            UnityEngine.Object.Destroy(_preview);
            _preview = null;
            _prefab = null;
            _previewCols = null;
            return;
        }

        _previewSRs = _preview.GetComponentsInChildren<SpriteRenderer>(true);
        ApplyTint(_invalidColor, force: true);

        _isPlacing = true;
        _canPlace = false;
    }

    public void Cancel()
    {
        _isPlacing = false;
        _canPlace = false;

        if (_preview != null)
            UnityEngine.Object.Destroy(_preview);

        _prefab = null;
        _preview = null;
        _footprint = null;
        _previewSRs = null;
        _previewCols = null;

        _hasLastTint = false;
    }

    /// <summary>Manager.Update()에서 매 프레임 호출</summary>
    public void Tick()
    {
        if (!_isPlacing || _preview == null)
        {
            if (_camera == null) _camera = Camera.main; // 지연 할당
            return;
        }

        // 1) 포인터 → 월드 평면(Z=_worldZ) 교차점
        Vector3 world = GetPointerOnWorldPlane();
        _preview.transform.position = world;

        // 2) 유효성 판정
        bool inside = IsInsideRectArea(_footprint);
        bool overlap = HasOverlapBySolidCollider(_footprint, _skin);
        _canPlace = inside && !overlap;

        ApplyTint(_canPlace ? _validColor : _invalidColor);

        // 3) 입력 처리
        bool placePressed = (Mouse.current?.leftButton.wasPressedThisFrame ?? false)
                         || (Touchscreen.current?.primaryTouch.press.wasPressedThisFrame ?? false);

        bool cancelPressed = (Mouse.current?.rightButton.wasPressedThisFrame ?? false)
                          || (Keyboard.current?.escapeKey.wasPressedThisFrame ?? false);

        if (_canPlace && placePressed) PlaceNow();
        if (cancelPressed) Cancel();
    }

    public void Dispose() => Cancel();

    // ====== 내부 구현 ======

    void PlaceNow()
    {
        var pos = _preview.transform.position;
        var rot = _preview.transform.rotation;

        var placed = UnityEngine.Object.Instantiate(_prefab, pos, rot);
        OnPlaced?.Invoke(placed);

        if (!_keepPlacing)
            Cancel();
    }

    // Rect 내부 판정: BoxCollider2D의 4개 꼭짓점이 모두 AABB(rectCenter ± rectHalf) 안에 있어야 함
    bool IsInsideRectArea(BoxCollider2D bc)
    {
        FillBoxWorldCorners(bc, _boxWorldCorners);

        Vector2 min = _rectCenter - _rectHalf;
        Vector2 max = _rectCenter + _rectHalf;

        for (int i = 0; i < 4; i++)
        {
            var p = _boxWorldCorners[i];
            if (p.x < min.x || p.x > max.x || p.y < min.y || p.y > max.y)
                return false;
        }
        return true;
    }

    // 겹침: 트리거가 아닌 콜라이더(any layer)와 겹치면 true
    bool HasOverlapBySolidCollider(BoxCollider2D bc, float skin)
    {
        GetWorldBox(bc, skin, out Vector2 center, out Vector2 size, out float angle);
        int hits = Physics2D.OverlapBoxNonAlloc(center, size, angle, _overlapCache, ~0);
        for (int i = 0; i < hits; i++)
        {
            var col = _overlapCache[i];
            if (col == null) continue;

            // 프리뷰 자신/자식 무시
            if (_preview != null && (col.transform == _preview.transform || col.transform.IsChildOf(_preview.transform)))
                continue;

            if (!col.isTrigger) return true; // solid collider 존재
        }
        return false;
    }

    static void FillBoxWorldCorners(BoxCollider2D bc, Vector3[] cornersOut)
    {
        Vector2 half = bc.size * 0.5f;
        Vector2 o = bc.offset;

        // 좌하, 좌상, 우하, 우상 (로컬)
        Vector3 c0 = new(o.x - half.x, o.y - half.y, 0f);
        Vector3 c1 = new(o.x - half.x, o.y + half.y, 0f);
        Vector3 c2 = new(o.x + half.x, o.y - half.y, 0f);
        Vector3 c3 = new(o.x + half.x, o.y + half.y, 0f);

        cornersOut[0] = bc.transform.TransformPoint(c0);
        cornersOut[1] = bc.transform.TransformPoint(c1);
        cornersOut[2] = bc.transform.TransformPoint(c2);
        cornersOut[3] = bc.transform.TransformPoint(c3);
    }

    void GetWorldBox(BoxCollider2D bc, float skin, out Vector2 center, out Vector2 size, out float angle)
    {
        center = bc.transform.TransformPoint(bc.offset);
        var s = bc.transform.lossyScale;
        size = new(Mathf.Abs(bc.size.x * s.x), Mathf.Abs(bc.size.y * s.y));

        size -= new Vector2(skin * 2f, skin * 2f);
        size = new(Mathf.Max(0.0001f, size.x), Mathf.Max(0.0001f, size.y));

        angle = bc.transform.eulerAngles.z;
    }

    Vector3 GetPointerOnWorldPlane()
    {
        if (_camera == null) _camera = Camera.main;
        if (_camera == null) return new Vector3(0f, 0f, _worldZ);

        Vector2 screenPos = Vector2.zero;
        if (Mouse.current != null)
            screenPos = Mouse.current.position.ReadValue();
        else if (Touchscreen.current != null)
            screenPos = Touchscreen.current.primaryTouch.position.ReadValue();

        // Ray-Plane(z=_worldZ) 교차로 안전한 스크린→월드 변환
        var ray = _camera.ScreenPointToRay(new Vector3(screenPos.x, screenPos.y, 0f));

        if (Mathf.Abs(ray.direction.z) < 1e-6f)
        {
            // 평행 특이 케이스: XY만 변환 후 z 고정
            var xy = _camera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
            xy.z = _worldZ;
            return xy;
        }

        float t = (_worldZ - ray.origin.z) / ray.direction.z;
        if (t < 0f) t = 0f;
        var hit = ray.origin + ray.direction * t;
        hit.z = _worldZ;
        return hit;
    }

    void ApplyTint(in Color c, bool force = false)
    {
        if (!force && _hasLastTint && _lastTint.Equals(c)) return;
        _hasLastTint = true;
        _lastTint = c;

        if (_previewSRs == null) return;
        for (int i = 0; i < _previewSRs.Length; i++)
            if (_previewSRs[i] != null) _previewSRs[i].color = c;
    }

    BoxCollider2D FindFootprint(GameObject go)
    {
        foreach (var bc in go.GetComponentsInChildren<BoxCollider2D>())
            if (bc != null && bc.gameObject.name.IndexOf("footprint", StringComparison.OrdinalIgnoreCase) >= 0)
                return bc;
        return go.GetComponentInChildren<BoxCollider2D>();
    }
}
