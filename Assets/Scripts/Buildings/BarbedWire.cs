using UnityEngine;
using System.Collections.Generic;

public class BarbedWire : Obstacle
{
    private BarbedWireData wireData;

    private void Awake()
    {
        wireData = data as BarbedWireData;
    }


    // 좀비가 철조망에 닿았을 때
    protected override void OnZombieEnter(Collider2D other)
    {
        base.OnZombieEnter(other);
        Zombie zombie = other.GetComponent<Zombie>();
        zombie.SetSlowed(wireData.slowFactor);
    }

    // 좀비가 철조망에서 벗어났을 때
    protected override void OnZombieExit(Collider2D other)
    {
        base.OnZombieExit(other);
        Zombie zombie = other.GetComponent<Zombie>();
        zombie.SetSlowed(1f);
    }
}
