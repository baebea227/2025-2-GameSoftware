// 20223085 배상혁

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
    public GameObject buildHelpPanel;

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

        // 텍스트 초기화
        UpdatePriceTexts();
    }

    private void UpdatePriceTexts()
    {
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
        MoneyManager.OnMoneyChanged += BlockBuyButton;
        
        UpdatePriceTexts(); 
    }

    private void OnDisable()
    {
        Train.OnTrainArrived -= ApplyUnlockState;
        BuildManager.OnExitBuildMode -= HideHelpPanel;
        MoneyManager.OnMoneyChanged -= BlockBuyButton;
    }

    private void BlockBuyButton()
    {
        var moneyManager = MoneyManager.Instance;
        var upgradeManager = UpgradeManager.Instance;

        if (moneyManager == null || upgradeManager == null) return;

        rifleTowerButton.interactable = moneyManager.hasMoney(upgradeManager.currentRifleStats.buildCost);
        flameTowerButton.interactable = moneyManager.hasMoney(upgradeManager.currentFlameStats.buildCost);
        barbedWireButton.interactable = moneyManager.hasMoney(upgradeManager.currentBarbedWireStats.buildCost);
    }

    private void ApplyUnlockState()
    {
        onBattleStartButton.interactable = true;
        rifleTowerButton.interactable = MoneyManager.Instance.hasMoney(UpgradeManager.Instance.currentRifleStats.buildCost);
        flameTowerButton.interactable = MoneyManager.Instance.hasMoney(UpgradeManager.Instance.currentFlameStats.buildCost);
        barbedWireButton.interactable = MoneyManager.Instance.hasMoney(UpgradeManager.Instance.currentBarbedWireStats.buildCost);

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

    private void ToggleBuildUI()
    {
        if(buildTextPanel != null) buildTextPanel.SetActive(false);
        if(buildHelpPanel != null) buildHelpPanel.SetActive(true);
    }

    public void ShowBuildMenu()
    {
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
        }
    }
}