using UnityEngine;

public class BuildUIManager : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("타워 선택 패널")]
    public GameObject buildMenuPanel; 

    // 닫기 버튼용 (건설 안 하고 그냥 닫을 때)
    public void OnCloseButtonClicked()
    {
        HideBuildMenu();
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