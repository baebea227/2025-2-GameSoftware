using UnityEngine;
using System;
using UnityEngine.UI;

public class BuildUIManager : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("타워 선택 패널")]
    public GameObject buildMenuPanel; 

    public Action OnBattleStart;

    public Button onBattleStartButton;
    public Button rifleTowerButton;
    public Button flameTowerButton;
    public Button barbedWireButton;

    public GameObject rifleTowerPrefab;
    public GameObject flameTowerPrefab;
    public GameObject barbedWirePrefab;

    BuildManager buildManager;
    
    void Start()
    {
        onBattleStartButton.onClick.AddListener(OnBattleStartButtonClicked);
        rifleTowerButton.onClick.AddListener(OnRifleTowerButtonClicked);
        flameTowerButton.onClick.AddListener(OnFlameTowerButtonClicked);
        barbedWireButton.onClick.AddListener(OnBarbedWireButtonClicked);

        buildManager = BuildManager.Instance;
    }

    public void OnBattleStartButtonClicked()
    {
        HideBuildMenu();
        OnBattleStart?.Invoke();
    }

    public void OnRifleTowerButtonClicked()
    {
        buildManager.EnterBuildMode(rifleTowerPrefab);
    }

    public void OnFlameTowerButtonClicked()
    {
        buildManager.EnterBuildMode(flameTowerPrefab);
    }

    public void OnBarbedWireButtonClicked()
    {
        buildManager.EnterBuildMode(barbedWirePrefab);
    }

    public void ShowBuildMenu()
    {
        if(buildMenuPanel != null) buildMenuPanel.SetActive(true);
    }

    public void HideBuildMenu()
    {
        if(buildMenuPanel != null) buildMenuPanel.SetActive(false);
    }
}