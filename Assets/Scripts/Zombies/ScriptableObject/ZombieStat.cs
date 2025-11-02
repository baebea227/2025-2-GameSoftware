using UnityEngine;

[CreateAssetMenu(menuName = "Stats/Zombie Stat")]
public class ZombieStat : ScriptableObject
{
    [SerializeField] private int health = 100;
    public int Health => health;

    [SerializeField] private int speed = 1;
    public int Speed => speed;

    [SerializeField] private int damage = 10;
    public int Damage => damage;

    // 탐지 범위
    [SerializeField] private float detectionRange = 5f;
    public float DetectionRange => detectionRange;

    // 공격 사거리
    [SerializeField] private float attackRange = 1.0f;
    public float AttackRange => attackRange;

    // 회전 속도 
    [SerializeField] private float rotationSpeed = 5f;
    public float RotationSpeed => rotationSpeed;

}
