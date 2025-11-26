using UnityEngine;

[CreateAssetMenu(menuName = "Stats/Zombie Stat")]
public class ZombieStat : ScriptableObject
{
    [SerializeField] private float health = 100;
    public float Health => health;

    [SerializeField] private float speed = 1;
    public float Speed => speed;

    [SerializeField] private float damage = 10;
    public float Damage => damage;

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
