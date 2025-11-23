using UnityEngine;
using System;

public class BuildUIManager : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("타워 선택 패널")]
    public GameObject buildMenuPanel; 

    public Action OnBattleStart;

    // 닫기 버튼
    public void OnCloseButtonClicked()
    {
        HideBuildMenu();
        OnBattleStart?.Invoke();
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