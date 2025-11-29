using UnityEngine;
using System;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance { get; private set; }

    public static Action OnMoneyChanged;

    public int Money { get; private set; }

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
        FlowManager.OnBattleEnd += ResultMoney;
    }

    public void OnDisable()
    {
        FlowManager.OnStartNewGame -= ResetMoney;
        FlowManager.OnBattleEnd -= ResultMoney;
    }

    private void ResultMoney()
    {
        AddMoney(200);
    }

    private void ResetMoney()
    {
        Money = 200;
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