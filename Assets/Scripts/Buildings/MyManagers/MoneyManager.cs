using UnityEngine;
using System;
using System.Collections;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance { get; private set; }

    public static Action OnMoneyChanged;

    public int Money { get; private set; }

    public AudioSource moneyAudioSource;
    public AudioClip moneyIncreaseSound;
    public AudioClip moneyDecreaseSound;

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
        StartCoroutine(DelayAddMoney());
    }

    private IEnumerator DelayAddMoney()
    {
        yield return new WaitForSeconds(1f);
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
        moneyAudioSource.PlayOneShot(moneyIncreaseSound, 0.15f);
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
            moneyAudioSource.PlayOneShot(moneyDecreaseSound, 0.15f);
            OnMoneyChanged?.Invoke();
        }
        else
        {
            Debug.LogWarning("[MoneyManager] 재화가 부족합니다. (현재 재화: " + Money + ", 필요 재화: " + amount + ")");
        }
    }
}