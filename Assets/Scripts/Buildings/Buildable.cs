using UnityEngine;

public abstract class Buildable : MonoBehaviour
{
    [SerializeField] protected BuildableData data;

    public int Id => data.id;
    public string Name => data.buildableName;
    public int Level { get; protected set; } = 1;

    public int Hp { get; protected set; }
    public int MaxHp => data.maxHp;
    public int BuildCost => data.buildCost;

    protected virtual void Awake()
    {
        if (data != null)
        {
            Hp = data.maxHp;
        }
        else
        {
            Debug.LogWarning($"{name}: BuildableData not assigned!");
        }
    }

    public virtual void TakeDamage(int amount)
    {
        Hp -= amount;
        if (Hp <= 0)
        {
            Hp = 0;
            DestroyStructure();
        }
    }

    protected virtual void DestroyStructure()
    {
        Debug.Log($"{Name} destroyed!");
        Destroy(gameObject);
    }
}
