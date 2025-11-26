using UnityEngine;
using TMPro;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance { get; private set; }

    public GameObject moneyPanelPrefab;
    private TextMeshProUGUI moneyText;
    private GameObject moneyPanelInstance;

    public int Money { get; private set; } = 500;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void OnEnable()
    {
        GameSceneManager.OnMainSceneReady += OpenMoneyPanel;
    }

    public void OnDisable()
    {
        GameSceneManager.OnMainSceneReady -= OpenMoneyPanel;
    }

    public void OpenMoneyPanel()
    {
        if (moneyPanelPrefab != null)
        {
            moneyPanelInstance = Instantiate(moneyPanelPrefab);
            moneyPanelInstance.transform.SetParent(GameObject.Find("Canvas").transform, false);

            moneyText = moneyPanelInstance.GetComponentInChildren<TextMeshProUGUI>();
            UpdateMoneyText();
        }
    }

    public void AddMoney(int amount)
    {
        Money += amount;
        UpdateMoneyText();
    }

    public bool hasMoney(int amount)
    {
        Debug.Log("[MoneyManager] 현재 재화: " + Money + ", 필요 재화: " + amount);
        return Money >= amount;
    }

    public void SpendMoney(int amount)
    {
        if (Money >= amount)
        {
            Money -= amount;
        }
        else
        {
            Debug.LogWarning("[MoneyManager] 재화가 부족합니다. (현재 재화: " + Money + ", 필요 재화: " + amount + ")");
        }
        UpdateMoneyText();
    }

    private void UpdateMoneyText()
    {
        if (moneyText != null)
        {
            moneyText.text = Money.ToString();
        }
    }
}