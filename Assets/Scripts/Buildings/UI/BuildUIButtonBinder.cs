using UnityEngine;
using System;
using UnityEngine.UI;
using TMPro;

public class BuildUIButtonBinder : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("타워 선택 패널 (전체 부모)")]
    public GameObject buildMenuPanel; 
    public GameObject buildTextPanel;
    public GameObject buildHelpPanel; // 건설 모드 진입 시 띄울 도움말(우클릭 취소 등)

    public static Action OnBattleStart;

    [Header("Buttons")]
    public Button onBattleStartButton;
    public Button rifleTowerButton;
    public Button flameTowerButton;
    public Button barbedWireButton;

    [Header("Prefabs")]
    public GameObject rifleTowerPrefab;
    public GameObject flameTowerPrefab;
    public GameObject barbedWirePrefab;

    [Header("Price Texts")]
    public TextMeshProUGUI rifleTowerText;
    public TextMeshProUGUI flameTowerText;
    public TextMeshProUGUI barbedWireText;

    [Header("Exceptions")]
    public GameObject HPBar;
    public GameObject MoneyPanel;

    private BuildManager buildManager;
    
    void Start()
    {
        // 버튼 리스너 연결
        onBattleStartButton.onClick.AddListener(OnBattleStartButtonClicked);
        rifleTowerButton.onClick.AddListener(OnRifleTowerButtonClicked);
        flameTowerButton.onClick.AddListener(OnFlameTowerButtonClicked);
        barbedWireButton.onClick.AddListener(OnBarbedWireButtonClicked);

        buildManager = BuildManager.Instance;

        // 초기엔 버튼 비활성화 (기차 도착 전)
        onBattleStartButton.interactable = false;
        rifleTowerButton.interactable = false;
        flameTowerButton.interactable = false;
        barbedWireButton.interactable = false;

        // 텍스트 초기화 (업그레이드 매니저에서 현재 가격 가져오기)
        UpdatePriceTexts();
    }

    private void UpdatePriceTexts()
    {
        // UpgradeManager가 초기화된 상태여야 안전함
        if (UpgradeManager.Instance != null)
        {
            rifleTowerText.text = $"{UpgradeManager.Instance.currentRifleStats.buildCost} $";
            flameTowerText.text = $"{UpgradeManager.Instance.currentFlameStats.buildCost} $";
            barbedWireText.text = $"{UpgradeManager.Instance.currentBarbedWireStats.buildCost} $";
        }
    }

    private void OnEnable()
    {
        Train.OnTrainArrived += ApplyUnlockState;
        BuildManager.OnExitBuildMode += HideHelpPanel;
        
        // 혹시 씬이 켜질 때마다 가격을 갱신하고 싶다면 여기서 호출
        UpdatePriceTexts(); 
    }

    private void OnDisable()
    {
        Train.OnTrainArrived -= ApplyUnlockState;
        BuildManager.OnExitBuildMode -= HideHelpPanel;
    }

    private void ApplyUnlockState()
    {
        onBattleStartButton.interactable = true;
        rifleTowerButton.interactable = true;
        flameTowerButton.interactable = true;
        barbedWireButton.interactable = true;

        ShowBuildText();
    }

    public void ShowBuildText()
    {
        if(buildTextPanel != null)
            buildTextPanel.SetActive(true);
    }

    public void OnBattleStartButtonClicked()
    {
        HideBuildMenu();
        OnBattleStart?.Invoke();
    }

    // 🔥 수정됨: EnterBuildMode에 Enum 타입(UpgradeTarget)을 함께 전달
    public void OnRifleTowerButtonClicked()
    {
        buildManager.EnterBuildMode(rifleTowerPrefab, UpgradeTarget.RifleTower);
        
        ToggleBuildUI();
    }

    public void OnFlameTowerButtonClicked()
    {
        buildManager.EnterBuildMode(flameTowerPrefab, UpgradeTarget.FlameTower);
        
        ToggleBuildUI();
    }

    public void OnBarbedWireButtonClicked()
    {
        buildManager.EnterBuildMode(barbedWirePrefab, UpgradeTarget.BarbedWire);
        
        ToggleBuildUI();
    }

    // 중복되는 UI 전환 로직을 함수로 묶음
    private void ToggleBuildUI()
    {
        if(buildTextPanel != null) buildTextPanel.SetActive(false);
        if(buildHelpPanel != null) buildHelpPanel.SetActive(true);
    }

    public void ShowBuildMenu()
    {
        // transform 바로 아래 자식들만 켬
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(true);
        }
    }

    public void HideBuildMenu()
    {
        // HP바와 돈 패널을 제외하고 다 끄기
        foreach (Transform child in transform)
        {
            if(child == HPBar.transform || child == MoneyPanel.transform) continue;
            child.gameObject.SetActive(false);
        }
    }

    public void HideHelpPanel()
    {
        if(buildHelpPanel != null) 
        {
            buildHelpPanel.SetActive(false);
            
            // 건설 취소/완료 시 다시 텍스트 패널을 보여줄지 결정 (기획에 따라 다름)
            // 보통 건설 모드가 끝나면 다시 타워 선택 텍스트가 보여야 한다면 아래 주석 해제
            // ShowBuildText(); 
        }
    }
}