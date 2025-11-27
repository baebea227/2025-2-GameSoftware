using UnityEngine;
using System;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance { get; private set; }

    public static Action OnMoneyChanged;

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
        FlowManager.OnStartNewGame += ResetMoney;
    }

    public void OnDisable()
    {
        FlowManager.OnStartNewGame -= ResetMoney;
    }

    private void ResetMoney()
    {
        Money = 500;
        OnMoneyChanged?.Invoke();
    }

    public void AddMoney(int amount)
    {
        Money += amount;
        OnMoneyChanged?.Invoke();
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
            OnMoneyChanged?.Invoke();
        }
        else
        {
            Debug.LogWarning("[MoneyManager] 재화가 부족합니다. (현재 재화: " + Money + ", 필요 재화: " + amount + ")");
        }
    }
}