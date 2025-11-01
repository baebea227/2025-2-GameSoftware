using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class ZombieStat : ScriptableObject
{
    [SerializeField]
    private int health = 100;
    public int Health { get { return health; } }

    [SerializeField]
    private int speed = 1;
    public int Speed { get { return speed; } }

    [SerializeField]
    private int damage = 10;
    public int Damage { get { return damage; } }


}
