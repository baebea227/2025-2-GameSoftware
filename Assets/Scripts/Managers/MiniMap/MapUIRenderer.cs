using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class MapUIRenderer : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("맵 전체 영역 RectTransform (도화지)")]
    public RectTransform mapRoot;

    [Tooltip("선들이 들어갈 부모 RectTransform")]
    public RectTransform linesRoot;

    [Tooltip("노드 버튼들이 들어갈 부모 RectTransform")]
    public RectTransform nodesRoot;

    [Tooltip("각 노드를 표시할 버튼 프리팹")]
    public Button nodeButtonPrefab;

    [Tooltip("노드 사이 선을 표시할 Image 프리팹 (가로줄 모양)")]
    public Image linePrefab;

    [Header("Layout")]
    [Tooltip("좌우 여백 (RectTransform 내부에서)")]
    public float paddingX = 50f;

    [Tooltip("상하 여백 (RectTransform 내부에서)")]
    public float paddingY = 50f;

    [Header("Visual")]
    [Tooltip("현재 위치한 노드 버튼 색")]
    public Color currentNodeColor = Color.yellow;

    [Tooltip("기본 버튼 색")]
    public Color defaultNodeColor = Color.white;

    [Header("Input (New Input System)")]
    [Tooltip("ESC 창 닫기 구현에 사용할 InputActionAsset")]
    public InputActionAsset UIactions;   // 여기다가 UI용 .inputactions 에셋 넣기

    private InputAction _closeMapAction;

    private readonly Dictionary<MapNode, Button> _nodeButtons = new Dictionary<MapNode, Button>();
    private readonly List<Image> _lines = new List<Image>();

    void OnEnable()
    {
        SetupInput();
        BuildUI();
    }

    void OnDisable()
    {
        TeardownInput();
    }

    // ====== Input 세팅 ======

    void SetupInput()
    {
        var map = UIactions.FindActionMap("UI", throwIfNotFound: false);
        if (map == null)
        {
            Debug.LogWarning("InputActionMap 'UI' 를 찾을 수 없습니다.");
            return;
        }

        _closeMapAction = map.FindAction("CloseMap", throwIfNotFound: false);
        if (_closeMapAction == null)
        {
            Debug.LogWarning("Action 'CloseMap' 을 찾을 수 없습니다.");
            return;
        }

        _closeMapAction.performed += OnCloseMap;
        _closeMapAction.Enable();
    }

    void TeardownInput()
    {
        if (_closeMapAction != null)
        {
            _closeMapAction.performed -= OnCloseMap;
            _closeMapAction.Disable();
            _closeMapAction = null;
        }
    }

    void OnCloseMap(InputAction.CallbackContext ctx)
    {
        // 이 스크립트가 붙어있는 패널을 끔
        if (gameObject.activeSelf)
        {
            gameObject.SetActive(false);
        }
    }

    // ====== 맵 UI 빌드 ======

    public void BuildUI()
    {
        if (Manager.MapGenerate.CurrentMap == null)
        {
            Manager.MapGenerate.StartNewRun();
        }

        ClearMapUI();
        RenderNodes(Manager.MapGenerate.CurrentMap);
        RenderConnections(Manager.MapGenerate.CurrentMap);
        UpdateNodeVisuals();
    }

    void ClearMapUI()
    {
        _nodeButtons.Clear();

        if (nodesRoot != null)
        {
            for (int i = nodesRoot.childCount - 1; i >= 0; i--)
            {
                Destroy(nodesRoot.GetChild(i).gameObject);
            }
        }

        if (linesRoot != null)
        {
            for (int i = linesRoot.childCount - 1; i >= 0; i--)
            {
                Destroy(linesRoot.GetChild(i).gameObject);
            }
        }

        _lines.Clear();
    }

    void RenderNodes(MapData map)
    {
        if (mapRoot == null || nodesRoot == null || nodeButtonPrefab == null)
        {
            Debug.LogWarning("mapRoot / nodesRoot / nodeButtonPrefab 중 하나가 설정되지 않았습니다.");
            return;
        }

        Rect rect = mapRoot.rect;
        float width = rect.width;
        float height = rect.height;

        float usableWidth = Mathf.Max(0f, width - paddingX * 2f);
        float usableHeight = Mathf.Max(0f, height - paddingY * 2f);

        int columnCount = map.columns.Count;
        if (columnCount == 0) return;

        for (int c = 0; c < columnCount; c++)
        {
            List<MapNode> column = map.columns[c];
            int rowCount = column.Count;
            if (rowCount == 0) continue;

            float tx = (columnCount == 1) ? 0.5f : (float)c / (columnCount - 1);

            for (int r = 0; r < rowCount; r++)
            {
                MapNode node = column[r];

                float ty = (rowCount == 1) ? 0.5f : (float)r / (rowCount - 1);

                float localX = -width * 0.5f + paddingX + usableWidth * tx;
                float localY = -height * 0.5f + paddingY + usableHeight * ty;

                Button btn = Instantiate(nodeButtonPrefab, nodesRoot);
                RectTransform rt = btn.GetComponent<RectTransform>();
                rt.anchoredPosition = new Vector2(localX, localY);

                Text text = btn.GetComponentInChildren<Text>();
                if (text != null)
                {
                    text.text = node.type.ToString();
                }

                MapNode capturedNode = node;
                btn.onClick.AddListener(() => OnNodeClicked(capturedNode));

                MiniMapNodeIcon icon = btn.GetComponent<MiniMapNodeIcon>();
                if (icon != null)
                {
                    icon.SetNodeType(node.type);
                }

                _nodeButtons[node] = btn;
            }
        }
    }

    void RenderConnections(MapData map)
    {
        if (linesRoot == null || linePrefab == null)
        {
            Debug.LogWarning("linesRoot 또는 linePrefab 이 설정되지 않아 선을 그릴 수 없습니다.");
            return;
        }

        foreach (var column in map.columns)
        {
            foreach (var node in column)
            {
                if (!_nodeButtons.TryGetValue(node, out var fromButton))
                    continue;

                RectTransform fromRT = fromButton.GetComponent<RectTransform>();
                Vector2 fromPos = fromRT.anchoredPosition;

                foreach (var next in node.nextNodes)
                {
                    if (!_nodeButtons.TryGetValue(next, out var toButton))
                        continue;

                    RectTransform toRT = toButton.GetComponent<RectTransform>();
                    Vector2 toPos = toRT.anchoredPosition;

                    Image line = Instantiate(linePrefab, linesRoot);
                    RectTransform lineRT = line.GetComponent<RectTransform>();

                    Vector2 mid = (fromPos + toPos) * 0.5f;
                    Vector2 dir = toPos - fromPos;
                    float length = dir.magnitude;
                    float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

                    lineRT.anchoredPosition = mid;
                    lineRT.sizeDelta = new Vector2(length, lineRT.sizeDelta.y);
                    lineRT.localRotation = Quaternion.Euler(0f, 0f, angle);

                    lineRT.SetAsFirstSibling();

                    var img = line.GetComponent<Image>();
                    if (img != null)
                        img.raycastTarget = false;

                    _lines.Add(line);
                }
            }
        }
    }

    void OnNodeClicked(MapNode node)
    {
        if (Manager.MapGenerate == null || node == null)
            return;

        if (!Manager.MapGenerate.CanMoveTo(node))
        {
            Debug.Log("이 노드로는 이동할 수 없습니다.");
            return;
        }

        Manager.MapGenerate.MoveTo(node);
        Debug.Log($"노드 이동: {node.type} (col {node.column}, row {node.row})");

        UpdateNodeVisuals();

        Manager.Flow.SetNextNode(node.type);
        Manager.Scene.LoadBattleScene();
    }

    void UpdateNodeVisuals()
    {
        if (Manager.MapGenerate == null)
            return;

        MapNode current = Manager.MapGenerate.CurrentNode;

        foreach (var pair in _nodeButtons)
        {
            MapNode node = pair.Key;
            Button btn = pair.Value;
            Image img = btn.GetComponent<Image>();
            if (img == null) continue;

            img.color = (node == current) ? currentNodeColor : defaultNodeColor;
        }
    }
}
