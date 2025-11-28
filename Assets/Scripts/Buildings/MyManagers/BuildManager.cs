using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance { get; private set; }

    public static Action OnExitBuildMode;

    public LayerMask buildableLayer;
    public LayerMask blockedLayer; 
    public LayerMask obstacleLayer;
    
    private GameObject buildingPrefab;
    private GameObject previewObject;

    private bool isBuildMode = false;
    
    private Camera mainCamera;

    public bool activeRifleTower = true;
    public bool activeFlameTower = false;
    public bool activeBarbedWire = true;

    public class BuiltTowerInfo
    {
        public GameObject towerPrefab;
        public Vector3 posOnTrain;
    }

    private List<BuiltTowerInfo> builtTowers = new List<BuiltTowerInfo>();

    private void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); }
        mainCamera = Camera.main;
    }

    void OnEnable()
    {
        GameSceneManager.OnMainSceneReady += RebuildTowers;
        FlowManager.OnStartNewGame += ResetTowers;
    }

    void OnDisable() 
    {
        GameSceneManager.OnMainSceneReady -= RebuildTowers;
        FlowManager.OnStartNewGame -= ResetTowers;
    }

    private void ResetTowers()
    {
        builtTowers.Clear();
    }

    void RebuildTowers()
    {
        GameObject trainObj = GameObject.FindWithTag("Train");

        if(trainObj == null) return;

        foreach(var info in builtTowers)
        {
            GameObject newTower = Instantiate(info.towerPrefab);
            newTower.transform.SetParent(trainObj.transform);

            newTower.transform.localPosition = info.posOnTrain;
        }
    }

    private void Update()
    {
        if(!isBuildMode) return;

        UpdatePreviewPosition();
        UpdatePreviewColor();

        // [좌클릭 감지] 설치 시도
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            TryPlaceTower();
        }

        // [우클릭 감지] 취소
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            Debug.Log("[BuildManager] 우클릭 감지됨 -> 건설 취소");
            ExitBuildMode();
        }
    }

    private void TryPlaceTower()
    {
        if (CanBuild()) 
        {
            PlaceTower();
        }
    }

    public void EnterBuildMode(GameObject prefab)
    {
        int cost = 0;
        if (prefab.TryGetComponent<Building>(out var b))
            cost = b.BuildCost;
        else if (prefab.TryGetComponent<Obstacle>(out var o))
            cost = o.BuildCost;

        if(MoneyManager.Instance.hasMoney(cost) == false) return;

        if (previewObject != null) Destroy(previewObject);

        buildingPrefab = prefab;
        isBuildMode = true;

        CreatePreview();
        UpdatePreviewPosition();

        StopAllCoroutines();
        StartCoroutine(BuildModeDelay());
    }

    private IEnumerator BuildModeDelay()
    {
        yield return null;
        yield return new WaitUntil(() => !Mouse.current.leftButton.isPressed);
    }

    private void CreatePreview()
    {
        previewObject = Instantiate(buildingPrefab);

        // 프리뷰 오브젝트 비활성화
        foreach(var col in previewObject.GetComponentsInChildren<Collider2D>()) col.enabled = false;
        foreach(var script in previewObject.GetComponentsInChildren<MonoBehaviour>()) script.enabled = false;

        // 프리뷰 오브젝트 반투명 처리
        foreach (var sr in previewObject.GetComponentsInChildren<SpriteRenderer>()) {
             Color c = sr.color;
             c.a = 0.5f;
             sr.color = c;
        }
    }

    private void UpdatePreviewPosition()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        if (previewObject == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector3 screenPos = mousePos;
        screenPos.z = 10f; 
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(screenPos);
        worldPos.z = 0f;

        previewObject.transform.position = worldPos;
    }

    private void UpdatePreviewColor()
    {
        if (previewObject == null) return;
        Color targetColor = CanBuild() ? Color.green : Color.red;
        foreach (var sr in previewObject.GetComponentsInChildren<SpriteRenderer>()) {
            Color c = sr.color;
            c.r = targetColor.r; c.g = targetColor.g; c.b = targetColor.b;
            sr.color = c;
        }
    }

    private bool CanBuild()
    {
        Vector3 pos = previewObject.transform.position;
        float checkRadius = 0.2f; // 감지 범위

        bool onValidGround = false;
        if(buildingPrefab.CompareTag("Obstacle"))
        {
            onValidGround = Physics2D.OverlapCircle(pos, checkRadius, obstacleLayer);
        }
        else
        {
            onValidGround = Physics2D.OverlapCircle(pos, checkRadius, buildableLayer);
        }

        // 조건 2: 이미 설치한 것과 겹치는가? -> 없어야 함 (No)
        bool hasBlocked = Physics2D.OverlapCircle(pos, checkRadius, blockedLayer);

        // 결론: 땅 위에는 있고(AND) 겹치지 않을 때만 true
        return onValidGround && !hasBlocked;
    }

    private void PlaceTower()
    {
        int buildCost = 0;
        if (buildingPrefab.TryGetComponent<Building>(out var b))
        {
            buildCost = b.BuildCost;
            MoneyManager.Instance.SpendMoney(buildCost);
            GameObject newObject = Instantiate(buildingPrefab, previewObject.transform.position, Quaternion.identity);

            // 기차 위에 유지
            newObject.transform.SetParent(GameObject.FindWithTag("Train").transform);
            BuiltTowerInfo info = new BuiltTowerInfo();
            info.towerPrefab = buildingPrefab;
            info.posOnTrain = newObject.transform.localPosition;

            builtTowers.Add(info);
        }
        else if (buildingPrefab.TryGetComponent<Obstacle>(out var o))
        {
            buildCost = o.BuildCost;
            MoneyManager.Instance.SpendMoney(buildCost);
            GameObject newObject = Instantiate(buildingPrefab, previewObject.transform.position, Quaternion.identity);
        }       

        ExitBuildMode();
    }

    public void ExitBuildMode()
    {
        if(previewObject != null) Destroy(previewObject);
        previewObject = null;
        isBuildMode = false;
        OnExitBuildMode?.Invoke();
    }

    // 디버그용: 설치 가능 범위 시각화
    private void OnDrawGizmos()
    {
        if (previewObject == null) return;

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(previewObject.transform.position, 0.2f); 
    }
}