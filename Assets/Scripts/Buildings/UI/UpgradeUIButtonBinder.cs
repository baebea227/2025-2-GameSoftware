using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeButton : MonoBehaviour
{
    public TextMeshProUGUI label;
    public Button button;
    public UpgradeDefinition data;


    void Start()
    {
        label.text = $"{data.upgradeName} (+{data.valueIncrease})";
        button.onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        UpgradeManager.Instance.ApplyUpgrade(data);
        button.interactable = false;
    }
}
