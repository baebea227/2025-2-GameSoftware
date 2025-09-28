using UnityEngine;

public class RifleTower : Structure
{
    public float Damage { get; private set; }
    public float Range { get; private set; }
    public float FireRate { get; private set; }

    public RifleTower(int id, Vector2 pos)
        : base(id, "Rifle Tower", 200, 100)
    {
        Damage = 25f;
        Range = 10f;
        FireRate = 1f;
        Position = pos;
    }

    public void Attack(Zombie target)
    {
        if (!IsActive || IsDestroyed) return;
        Debug.Log($"좀비에게 {Damage} 만큼의 데미지 입힘");
        //target.TakeDamage(Damage);
    }
}
