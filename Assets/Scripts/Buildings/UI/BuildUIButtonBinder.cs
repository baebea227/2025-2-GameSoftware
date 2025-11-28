using UnityEngine;
using System;
using UnityEngine.UI;
using TMPro;

public class BuildUIButtonBinder : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("타워 선택 패널")]
    public GameObject buildMenuPanel; 
    public GameObject buildTextPanel;
    public GameObject buildHelpPanel;

    public static Action OnBattleStart;

    public Button onBattleStartButton;
    public Button rifleTowerButton;
    public Button flameTowerButton;
    public Button barbedWireButton;

    public GameObject rifleTowerPrefab;
    public GameObject flameTowerPrefab;
    public GameObject barbedWirePrefab;

    public TextMeshProUGUI rifleTowerText;
    public TextMeshProUGUI flameTowerText;
    public TextMeshProUGUI barbedWireText;

    public GameObject HPBar;
    public GameObject MoneyPanel;

    BuildManager buildManager;
    
    void Start()
    {
        onBattleStartButton.onClick.AddListener(OnBattleStartButtonClicked);
        rifleTowerButton.onClick.AddListener(OnRifleTowerButtonClicked);
        flameTowerButton.onClick.AddListener(OnFlameTowerButtonClicked);
        barbedWireButton.onClick.AddListener(OnBarbedWireButtonClicked);

        buildManager = BuildManager.Instance;

        onBattleStartButton.interactable = false;
        rifleTowerButton.interactable = false;
        flameTowerButton.interactable = false;
        barbedWireButton.interactable = false;

        rifleTowerText.text = $"{rifleTowerPrefab.GetComponent<Building>().BuildCost} $";
        flameTowerText.text = $"{flameTowerPrefab.GetComponent<Building>().BuildCost} $";
        barbedWireText.text = $"{barbedWirePrefab.GetComponent<Obstacle>().BuildCost} $";
    }

    private void OnEnable()
    {
        Train.OnTrainArrived += ApplyUnlockState;
        BuildManager.OnExitBuildMode += HideHelpPanel;
    }

    private void OnDisable()
    {
        Train.OnTrainArrived -= ApplyUnlockState;
        BuildManager.OnExitBuildMode -= HideHelpPanel;
    }

    private void ApplyUnlockState()
    {
        onBattleStartButton.interactable = true;
        rifleTowerButton.interactable = buildManager.activeRifleTower;
        flameTowerButton.interactable = buildManager.activeFlameTower;
        barbedWireButton.interactable = buildManager.activeBarbedWire;

        ShowBuildText();
    }

    public void ShowBuildText()
    {
        buildTextPanel.SetActive(true);
    }

    public void OnBattleStartButtonClicked()
    {
        HideBuildMenu();
        OnBattleStart?.Invoke();
    }

    public void OnRifleTowerButtonClicked()
    {
        buildManager.EnterBuildMode(rifleTowerPrefab);
        buildTextPanel.SetActive(false);
        buildHelpPanel.SetActive(true);
    }

    public void OnFlameTowerButtonClicked()
    {
        buildManager.EnterBuildMode(flameTowerPrefab);
        buildTextPanel.SetActive(false);
        buildHelpPanel.SetActive(true);
    }

    public void OnBarbedWireButtonClicked()
    {
        buildManager.EnterBuildMode(barbedWirePrefab);
        buildTextPanel.SetActive(false);
        buildHelpPanel.SetActive(true);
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
        foreach (Transform child in transform)
        {
            if(child == HPBar.transform || child == MoneyPanel.transform) continue;
            child.gameObject.SetActive(false);
        }
    }

    public void HideHelpPanel()
    {
        buildHelpPanel.SetActive(false);
    }
}