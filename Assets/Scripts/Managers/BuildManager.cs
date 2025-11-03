using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// 빌드·제거·이동 모드 제어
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

        Vector2Int cell = Manager.Grid.WorldToGrid(worldPos);

        // 프리뷰 위치 갱신
        if (preview != null)
        {
            if (currentMode == Mode.Build || (currentMode == Mode.Move && movingInfo != null))
            {
                Vector2Int size = currentMode == Mode.Build ? currentData.size : movingInfo.Data.size;
                Vector2Int bottomLeft = ComputeBottomLeft(cell, size);
                Vector3 worldBL = Manager.Grid.GridToWorld(bottomLeft);
                Vector3 offset = new Vector3((size.x - 1) * Manager.Grid.CellSize * 0.5f,
                                             (size.y - 1) * Manager.Grid.CellSize * 0.5f, 0f);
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

    static Vector2Int ComputeBottomLeft(Vector2Int pivot, Vector2Int size)
    {
        float xOff = (size.x - 1) * 0.5f;
        float yOff = (size.y - 1) * 0.5f;
        int bottomX = Mathf.FloorToInt(pivot.x - xOff);
        int bottomY = Mathf.FloorToInt(pivot.y - yOff);
        return new Vector2Int(bottomX, bottomY);
    }

    void HandleBuildMode(Vector2Int cell, bool leftClick)
    {
        Vector2Int bottomLeft = ComputeBottomLeft(cell, currentData.size);
        bool clear = Manager.Grid.AreaClear(bottomLeft, currentData.size);
        SetPreviewColor(clear);
        if (leftClick && clear)
        {
            Manager.Grid.PlaceBuilding(currentData, bottomLeft);
        }
    }

    void HandleRemoveMode(Vector2Int cell, bool leftClick)
    {
        var info = Manager.Grid.GetBuildingAt(cell);
        SetPreviewColor(info == null);
        if (leftClick && info != null)
            Manager.Grid.RemoveBuilding(info);
    }

    void HandleMoveMode(Vector2Int cell, bool leftClick)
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
            Vector2Int bottomLeft = ComputeBottomLeft(cell, movingInfo.Data.size);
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
