using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// 빌드·제거·이동 모드 제어 (실수 크기 건물 지원 버전)
//
// GridManager가 Vector2Int 대신 Vector2 기반으로 수정된 것에 맞춰
// BuildManager 역시 셀 좌표와 크기를 Vector2를 사용하도록 업데이트한 버전입니다.
// 마우스 포인터로부터 얻은 그리드 좌표는 실수이며, ComputeBottomLeft는 실수 크기의
// 건물을 중앙 정렬하기 위해 오프셋을 계산한 뒤 floor 연산을 통해 좌측 하단 셀을 계산합니다.
//
// PlaceableBuildingData.size가 Vector2 타입이라고 가정합니다.

public class BuildManager
{
    enum Mode { None, Build, Remove, Move }
    Mode currentMode = Mode.None;

    PlaceableBuildingData currentData;
    GameObject preview;
    GridManager.BuildingInfo movingInfo;

    private InputAction pointerAction;
    private InputAction leftClickAction;
    private InputAction rightClickAction;

    public void init()
    {
        ConfigureFromAsset("BuildActions");
    }

    private void ConfigureFromAsset(string assetName)
    {
        var asset = Resources.Load<InputActionAsset>(assetName);
        if (asset == null)
        {
            Debug.LogError($"InputActionAsset '{assetName}'을(를) 찾지 못했습니다.");
            return;
        }

        var pointer = asset.FindAction("Pointer", throwIfNotFound: true);
        var leftClick = asset.FindAction("LeftClick", throwIfNotFound: true);
        var rightClick = asset.FindAction("RightClick", throwIfNotFound: true);

        ConfigureInputActions(pointer, leftClick, rightClick);
    }

    // 외부에서 액션을 전달하는 메서드
    private void ConfigureInputActions(InputAction pointer, InputAction leftClick, InputAction rightClick)
    {
        pointerAction = pointer;
        leftClickAction = leftClick;
        rightClickAction = rightClick;

        pointerAction.Enable();
        leftClickAction.Enable();
        rightClickAction.Enable();
    }

    public bool IsActive => currentMode != Mode.None;

    public void EnterBuildMode(PlaceableBuildingData data)
    {
        ExitCurrentMode();
        currentMode = Mode.Build;
        currentData = data;
        CreatePreview();
    }

    public void EnterRemoveMode()
    {
        ExitCurrentMode();
        currentMode = Mode.Remove;
        currentData = null;
        CreatePreview();
    }

    public void EnterMoveMode()
    {
        ExitCurrentMode();
        currentMode = Mode.Move;
        movingInfo = null;
        currentData = null;
        CreatePreview();
    }

    public void ExitCurrentMode()
    {
        currentMode = Mode.None;
        currentData = null;
        movingInfo = null;
        DestroyPreview();
    }

    public void Update()
    {
        if (currentMode == Mode.None) return;

        // UI 위에 마우스가 있을 때는 프리뷰를 숨긴다.
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            if (preview && preview.activeSelf)
                preview.SetActive(false);
            return;
        }

        Vector2 screenPos = pointerAction.ReadValue<Vector2>();
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPos);
        bool leftClick = leftClickAction.WasPressedThisFrame();
        bool rightClick = rightClickAction.WasPressedThisFrame();

        // 월드 좌표를 그리드 좌표(실수)로 변환
        Vector2 cell = Manager.Grid.WorldToGrid(worldPos);

        // 프리뷰 위치 갱신
        if (preview != null)
        {
            if (currentMode == Mode.Build || (currentMode == Mode.Move && movingInfo != null))
            {
                Vector2 size = currentMode == Mode.Build ? currentData.size : movingInfo.Data.size;
                Vector2 bottomLeft = ComputeBottomLeft(cell, size);
                Vector3 worldBL = Manager.Grid.GridToWorld(bottomLeft);
                Vector3 offset = new Vector3((size.x - 1f) * Manager.Grid.CellSize * 0.5f,
                                             (size.y - 1f) * Manager.Grid.CellSize * 0.5f, 0f);
                preview.transform.position = worldBL + offset;
            }
            else
            {
                preview.transform.position = Manager.Grid.GridToWorld(cell);
            }
            preview.SetActive(true);
        }

        switch (currentMode)
        {
            case Mode.Build:
                HandleBuildMode(cell, leftClick);
                break;
            case Mode.Remove:
                HandleRemoveMode(cell, leftClick);
                break;
            case Mode.Move:
                HandleMoveMode(cell, leftClick);
                break;
        }

        if (rightClick) ExitCurrentMode();
    }

    /// <summary>
    /// 중앙 셀(pivot)과 건물 크기(size)에 기반하여 좌측 하단 셀을 계산합니다.
    ///
    /// 기존 구현은 (size - 1) 오프셋을 사용해 항상 정수 셀 경계에 맞추어
    /// 결과적으로 0.5×0.5와 같은 작은 크기의 건물을 한 셀에 하나밖에 배치하지 못했습니다.
    /// 이 버전은 pivot.x를 size.x 단위로 양자화(floor)하여 건물 크기에 맞춰
    /// 그리드의 부분 셀에 배치할 수 있도록 합니다. 예를 들어 size.x가 0.5일 때
    /// pivot.x를 0.5 단위로 나눈 후 floor 연산을 수행하여 하단 좌표를 구하면
    /// 하나의 셀 안에서도 0.0, 0.5 등 두 가지 위치에 배치할 수 있습니다.
    ///
    /// size.x나 size.y가 0인 경우의 방어 코드를 추가하여 0으로 나누는 상황을 방지합니다.
    /// </summary>
    static Vector2 ComputeBottomLeft(Vector2 pivot, Vector2 size)
    {
        // 최소값 방어 처리
        float sx = Mathf.Max(size.x, 0.0001f);
        float sy = Mathf.Max(size.y, 0.0001f);

        int cellFloorX = Mathf.FloorToInt(pivot.x);
        float fractX = pivot.x - cellFloorX;
        int stepX = Mathf.FloorToInt(fractX / sx);
        float bottomX = cellFloorX + stepX * sx;

        int cellFloorY = Mathf.FloorToInt(pivot.y);
        float fractY = pivot.y - cellFloorY;
        int stepY = Mathf.FloorToInt(fractY / sy);
        float bottomY = cellFloorY + stepY * sy;

        return new Vector2(bottomX, bottomY);
    }


    void HandleBuildMode(Vector2 cell, bool leftClick)
    {
        Vector2 bottomLeft = ComputeBottomLeft(cell, currentData.size);
        bool clear = Manager.Grid.AreaClear(bottomLeft, currentData.size);
        SetPreviewColor(clear);
        if (leftClick && clear)
        {
            Manager.Grid.PlaceBuilding(currentData, bottomLeft);
        }
    }

    void HandleRemoveMode(Vector2 cell, bool leftClick)
    {
        var info = Manager.Grid.GetBuildingAt(cell);
        SetPreviewColor(info == null);
        if (leftClick && info != null)
            Manager.Grid.RemoveBuilding(info);
    }

    void HandleMoveMode(Vector2 cell, bool leftClick)
    {
        if (movingInfo == null)
        {
            var info = Manager.Grid.GetBuildingAt(cell);
            if (info != null && leftClick)
            {
                movingInfo = info;
                Manager.Grid.RemoveBuilding(info);
                currentData = info.Data;
                DestroyPreview();
                CreatePreview();
            }
            else
            {
                SetPreviewColor(info == null);
            }
        }
        else
        {
            Vector2 bottomLeft = ComputeBottomLeft(cell, movingInfo.Data.size);
            bool clear = Manager.Grid.AreaClear(bottomLeft, movingInfo.Data.size);
            SetPreviewColor(clear);
            if (leftClick && clear)
            {
                Manager.Grid.PlaceBuilding(movingInfo.Data, bottomLeft);
                ExitCurrentMode();
            }
        }
    }

    void CreatePreview()
    {
        DestroyPreview();
        switch (currentMode)
        {
            case Mode.Build:
                if (currentData == null) return;
                preview = Object.Instantiate(currentData.prefab);
                break;
            case Mode.Remove:
                break;
            case Mode.Move:
                if (currentData == null) return;
                preview = Object.Instantiate(currentData.prefab);
                break;
        }
        if (preview == null) return;

        preview.name = (currentData != null ? currentData.name : currentMode.ToString()) + "_Preview";
        foreach (var col in preview.GetComponentsInChildren<Collider2D>())
            col.enabled = false;
        foreach (var col in preview.GetComponentsInChildren<Collider>())
            col.enabled = false;

        foreach (var sr in preview.GetComponentsInChildren<SpriteRenderer>())
        {
            Color c = sr.color;
            c.a = 0.5f;
            sr.color = c;
        }
        foreach (var rend in preview.GetComponentsInChildren<Renderer>())
        {
            if (rend is SpriteRenderer) continue;
            var mat = new Material(rend.material);
            Color c = mat.color;
            c.a = 0.5f;
            mat.color = c;
            rend.material = mat;
        }
    }

    void DestroyPreview()
    {
        if (preview != null)
        {
            Object.Destroy(preview);
            preview = null;
        }
    }

    void SetPreviewColor(bool canPlace)
    {
        if (preview == null) return;
        Color target = canPlace ? new Color(0f, 1f, 0f, 0.5f) : new Color(1f, 0f, 0f, 0.5f);
        foreach (var sr in preview.GetComponentsInChildren<SpriteRenderer>())
        {
            Color c = target;
            c.a = sr.color.a;
            sr.color = c;
        }
        foreach (var rend in preview.GetComponentsInChildren<Renderer>())
        {
            if (rend is SpriteRenderer) continue;
            Color c = target;
            c.a = rend.material.color.a;
            rend.material.color = c;
        }
    }
}