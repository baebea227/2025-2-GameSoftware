using UnityEngine;

[CreateAssetMenu(fileName = "NewRifleTowerData", menuName = "Game/Structures/RifleTower Data")]
public class RifleTowerData : BuildableData
{
    [Header("공격 속성")]
    public int damage = 20;
    public float fireRate = 1.0f;
    public float range = 3.0f;
}