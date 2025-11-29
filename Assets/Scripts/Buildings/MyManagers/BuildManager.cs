using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance { get; private set; }
    public static Action OnExitBuildMode;

    [Header("Settings")]
    public LayerMask buildableLayer;
    public LayerMask blockedLayer; 
    public LayerMask obstacleLayer;

    // 현재 건설 중인 타워 정보
    private GameObject currentPrefab;
    private GameObject previewObject;
    private UpgradeTarget currentBuildType; // 🔥 현재 짓고 있는 게 뭔지 기억

    private bool isBuildMode = false;
    private Camera mainCamera;

    [Header("Sounds")]
    public AudioSource buildAudioSource;
    public AudioClip buildSuccessSound;
    public AudioClip buildFailSound;

    // 타워 복구용 데이터
    [System.Serializable]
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

    // ---------------------- 건설 모드 진입 ----------------------

    // 🔥 변경됨: 프리팹과 함께 '어떤 타워인지(Enum)'를 받아야 함
    public void EnterBuildMode(GameObject prefab, UpgradeTarget type)
    {
        // 1. 현재 업그레이드 매니저에서 비용 가져오기
        int cost = UpgradeManager.Instance.GetCurrentBuildCost(type);

        // 2. 돈 확인
        if (MoneyManager.Instance.hasMoney(cost) == false) 
        {
            Debug.Log("돈이 부족합니다!");
            return;
        }

        // 3. 초기화
        if (previewObject != null) Destroy(previewObject);

        currentPrefab = prefab;
        currentBuildType = type; // 타입 저장
        isBuildMode = true;

        // 4. 프리뷰 생성
        CreatePreview();
        UpdatePreviewPosition();

        // 입력 딜레이 (클릭하자마자 설치되는 것 방지)
        StopAllCoroutines();
        StartCoroutine(BuildModeDelay());
    }

    private void CreatePreview()
    {
        previewObject = Instantiate(currentPrefab);

        // 기능 비활성화 (스크립트, 콜라이더 등)
        foreach (var col in previewObject.GetComponentsInChildren<Collider2D>()) col.enabled = false;
        foreach (var script in previewObject.GetComponentsInChildren<MonoBehaviour>()) script.enabled = false;

        // 반투명 처리
        foreach (var sr in previewObject.GetComponentsInChildren<SpriteRenderer>())
        {
            Color c = sr.color;
            c.a = 0.5f;
            sr.color = c;
        }
    }

    // ---------------------- 메인 루프 ----------------------

    private void Update()
    {
        if (!isBuildMode) return;

        UpdatePreviewPosition();
        UpdatePreviewColor();

        // 좌클릭: 설치 시도
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            TryPlaceTower();
        }

        // 우클릭: 취소
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            ExitBuildMode();
        }
    }

    private void TryPlaceTower()
    {
        if (CanBuild())
        {
            PlaceTower();
        }
        else
        {
            buildAudioSource.PlayOneShot(buildFailSound, 0.5f);
        }
    }

    private void PlaceTower()
    {
        // 1. 다시 한 번 정확한 비용 가져오기
        int cost = UpgradeManager.Instance.GetCurrentBuildCost(currentBuildType);

        // 2. 돈 차감
        MoneyManager.Instance.SpendMoney(cost);

        // 3. 실제 생성
        GameObject newTower = Instantiate(currentPrefab, previewObject.transform.position, Quaternion.identity);

        // 4. 기차에 부착 (Train 태그가 있다고 가정)
        // "Obstacle" 태그가 아닐 때만 -> 기차에 붙이고 & 복구 리스트에 저장
        if (!currentPrefab.CompareTag("Obstacle"))
        {
            GameObject train = GameObject.FindWithTag("Train");
            if (train != null)
            {
                newTower.transform.SetParent(train.transform);
                
                builtTowers.Add(new BuiltTowerInfo 
                { 
                    towerPrefab = currentPrefab, 
                    posOnTrain = newTower.transform.localPosition
                });
            }
        }

        Debug.Log($"{currentBuildType} 설치 완료! 비용: {cost}");

        buildAudioSource.PlayOneShot(buildSuccessSound, 0.2f);
        
        // 건설 후 모드 종료 (연속 건설을 원하면 이 줄만 지우면 됨)
        ExitBuildMode();
    }

    // ---------------------- 유틸리티 ----------------------

    private bool CanBuild()
    {
        if (previewObject == null) return false;

        Vector3 pos = previewObject.transform.position;
        float checkRadius = 0.2f;

        // 장애물인지 타워인지에 따라 설치 가능 땅이 다름 (필요시 로직 유지)
        LayerMask targetLayer = currentPrefab.CompareTag("Obstacle") ? obstacleLayer : buildableLayer;

        bool onValidGround = Physics2D.OverlapCircle(pos, checkRadius, targetLayer);
        bool isBlocked = Physics2D.OverlapCircle(pos, checkRadius, blockedLayer);

        return onValidGround && !isBlocked;
    }

    private void UpdatePreviewPosition()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        if (previewObject == null) return;

        Vector3 mousePos = mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        mousePos.z = 0f;
        previewObject.transform.position = mousePos;
    }

    private void UpdatePreviewColor()
    {
        if (previewObject == null) return;
        Color targetColor = CanBuild() ? Color.green : Color.red;

        foreach (var sr in previewObject.GetComponentsInChildren<SpriteRenderer>())
        {
            Color c = sr.color;
            c.r = targetColor.r; c.g = targetColor.g; c.b = targetColor.b;
            sr.color = c;
        }
    }

    private IEnumerator BuildModeDelay()
    {
        // UI 버튼 누른 클릭이 바로 맵 터치로 인식되지 않게 대기
        yield return null; 
        yield return new WaitUntil(() => !Mouse.current.leftButton.isPressed);
    }

    public void ExitBuildMode()
    {
        if (previewObject != null) Destroy(previewObject);
        previewObject = null;
        isBuildMode = false;
        OnExitBuildMode?.Invoke();
    }

    // ---------------------- 씬 복구 로직 ----------------------

    private void ResetTowers()
    {
        builtTowers.Clear();
    }

    private void RebuildTowers()
    {
        GameObject trainObj = GameObject.FindWithTag("Train");
        if (trainObj == null) return;

        foreach (var info in builtTowers)
        {
            GameObject newTower = Instantiate(info.towerPrefab);
            newTower.transform.SetParent(trainObj.transform);
            newTower.transform.localPosition = info.posOnTrain;
        }
    }
}