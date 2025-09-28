public class RifleTower : Structure
{
    public float Damage { get; private set; }
    public float Range { get; private set; }
    public float FireRate { get; private set; }

    public RifleTower(int id, Vector3 pos)
        : base(id, "Rifle Tower", 200, 100, 5f)
    {
        Damage = 25f;
        Range = 10f;
        FireRate = 1f;
        Position = pos;
    }

    public void Attack(Zombie target)
    {
        if (!IsActive || IsDestroyed) return;
        target.TakeDamage(Damage);
    }
}
