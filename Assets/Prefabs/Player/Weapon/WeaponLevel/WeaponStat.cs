using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "WeaponStat",
    menuName = "Game/Weapon Stat"
)]
public class WeaponStat : ScriptableObject
{
    public string Level = "basic";
    public float radius = 1f;
    public float bullet_speed = 10f;
    public float fireInterval = 0.5f;
    public float damage = 10f;

}
