using UnityEngine;

public abstract class Structure : MonoBehaviour
{
    public int Id { get; private set; }
    public string Name { get; protected set; }
    public int Level { get; protected set; }

    public float Hp { get; protected set; }
    public float MaxHp { get; protected set; }

    public int BuildCost { get; protected set; }

    public Vector2 Position { get; protected set; }

    public bool IsActive { get; protected set; }
    public bool IsDestroyed { get; protected set; }

    public Structure(int id, string name, float maxHp, int buildCost)
    {
        Id = id;
        Name = name;
        MaxHp = maxHp;
        Hp = maxHp;
        BuildCost = buildCost;
        IsActive = true;
        IsDestroyed = false;
        Level = 1;
    }

    public virtual void TakeDamage(float amount)
    {
        if (IsDestroyed) return;

        Hp -= amount;
        if (Hp <= 0)
        {
            Hp = 0;
            DestroyStructure();
        }
    }

    public virtual void Repair(float amount) {}

    public virtual void Upgrade() {}

    protected virtual void DestroyStructure()
    {
        IsDestroyed = true;
        IsActive = false;
        Debug.Log($"{Name} destroyed!");
    }
}