using UnityEngine;

public abstract class Buildable : MonoBehaviour
{
    [SerializeField] protected BuildableData data;

    public int Id => data.id;
    public string Name => data.buildableName;

    public int Hp { get; protected set; }
    public int MaxHp => data.maxHp;
    public int BuildCost => data.buildCost;

    protected virtual void Awake()
    {
        Hp = data.maxHp;
    }

    protected virtual void OnZombieEnter(Collider2D other)
    {
        Debug.Log($"[Buildable] 좀비가 {Name}에 닿음");
    }

    protected virtual void OnZombieExit(Collider2D other)
    {
        Debug.Log($"[Buildable] 좀비가 {Name}에서 벗어남");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Zombie"))
        {
            OnZombieEnter(other);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Zombie"))
        {
            OnZombieExit(other);
        }
    }
    
    public virtual void TakeDamage(int amount)
    {
        Debug.Log($"[Buildable] {Name}의 Hp감소: {Hp} -> {Hp-amount}");
        Hp -= amount;
        if (Hp <= 0)
        {
            Hp = 0;
            DestroyStructure();
        }
    }

    protected virtual void DestroyStructure()
    {
        Debug.Log($"[Buildable] {Name} 파괴됨");
        Destroy(gameObject);
    }
}
