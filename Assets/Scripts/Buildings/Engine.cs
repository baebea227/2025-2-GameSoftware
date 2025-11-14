using UnityEngine;

public class Engine : MonoBehaviour
{
    [SerializeField] protected EngineData data;
    SpriteRenderer spriteRenderer;

    public int currentHP { get; protected set; }
    public int maxHP => data.maxHp;

    HPBarInstance bar;

    private void Awake()
    {
        currentHP = data.maxHp;
    }

    private void Start()
    {
        bar = HPBar.makeHPBar(this, maxHP, currentHP, offset: new Vector3(0, 1f));
    }

    public virtual void TakeDamage(int amount)
    {

        Debug.Log($"[Engine] Engine의 Hp감소: {currentHP} -> {currentHP-amount}");
        currentHP -= amount;
        bar?.updateHPBar(currentHP);

        if (currentHP <= 0)
        {
            currentHP = 0;
            bar?.removeHPBar();
            //GameOver();
            // 엔진 파괴 처리
            Debug.Log("[Engine] Engine 파괴");
        }
    }

}
