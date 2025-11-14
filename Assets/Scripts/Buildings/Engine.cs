using UnityEngine;

public class Engine : MonoBehaviour
{
    [SerializeField] protected EngineData data;

    public int Hp { get; protected set; }
    public int MaxHp => data.maxHp;

    void Awake()
    {
        Hp = data.maxHp;
    }

    public virtual void TakeDamage(int amount)
    {
        Debug.Log($"[Engine] Engine의 Hp감소: {Hp} -> {Hp-amount}");
        Hp -= amount;
        if (Hp <= 0)
        {
            Hp = 0;
            //GameOver();
        }
    }

}
