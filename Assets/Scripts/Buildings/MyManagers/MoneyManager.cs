using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance { get; private set; }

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

    public int Money { get; private set; } = 0;

    public void AddMoney(int amount)
    {
        Money += amount;
    }

    public bool SpendMoney(int amount)
    {
        if (Money >= amount)
        {
            Money -= amount;
            return true;
        }
        else
        {
            Debug.LogWarning("[MoneyManager] 재화가 부족합니다. (현재 재화: " + Money + ", 필요 재화: " + amount + ")");
        }
        
        return false;
    }


}