using UnityEngine;
using TMPro;

public class MoneyPanel : MonoBehaviour
{
    private TextMeshProUGUI moneyText;

    private void Awake()
    {
        moneyText = GetComponentInChildren<TextMeshProUGUI>(true);  
    }

    private void OnEnable()
    {
        MoneyManager.OnMoneyChanged += UpdateMoneyText;
        FlowManager.OnBattleEnd += ShowMoneyPanel;
        FlowManager.OnMainSceneEnd += HideMoneyPanel;

        UpdateMoneyText();
    }

    private void OnDisable()
    {
        MoneyManager.OnMoneyChanged -= UpdateMoneyText;
        FlowManager.OnBattleEnd -= ShowMoneyPanel;
        FlowManager.OnMainSceneEnd -= HideMoneyPanel;
    }

    public void ShowMoneyPanel()
    {
        gameObject.SetActive(true);
        UpdateMoneyText();
    }

    public void HideMoneyPanel()
    {
        gameObject.SetActive(false);
    }

    public void UpdateMoneyText()
    {
        if (moneyText != null)
        {
            moneyText.text = MoneyManager.Instance.Money.ToString();
        }
    }
}
