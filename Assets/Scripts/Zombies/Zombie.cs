using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Zombie : MonoBehaviour
{
    public ZombieStat zombieStat;

    private float health;
    private float speed;
    private float damage;
    private float currentHealth;
    private float dectionRange;
    private float attackRange;
    private float rotationSpeed;

    private HPBarInstance hpBar;

    private float lastAttackTime = 0f;
    private float attackCooldown = 1.0f;
    public LayerMask targetLayers;
    private GameObject currentTarget;
    public GameObject engine;

    public float detectionRange = 5f;

    private bool isSlowed = false;
    private float originalSpeed;

    void Start()
    {
        if (zombieStat != null)
        {
            health = zombieStat.Health;
            speed = zombieStat.Speed;
            damage = zombieStat.Damage;
            currentHealth = health;
            dectionRange = zombieStat.DetectionRange;
            attackRange = zombieStat.AttackRange;
            rotationSpeed = zombieStat.RotationSpeed;
        }

        originalSpeed = speed;  // 기본 속도 저장

        currentTarget = engine;
        hpBar = HPBar.makeHPBar(this, health, currentHealth);
    }

    void Update()
    {
        GameObject nearest = FindNearestTarget();
        if (nearest != null)
        {
            currentTarget = nearest;
        }

        MoveTowardsTarget();
        TryAttack();
    }

    // 둔화 적용    
    public void SetSlowed(float slowFactor, float sec = 2f)
    {
        if (isSlowed) return; // 이미 중복인지 판단 

        isSlowed = true;
        speed = originalSpeed * Mathf.Clamp(slowFactor, 0f, 1f);
        StartCoroutine(ResetSlowAfterDelay(sec));
    }

    private IEnumerator ResetSlowAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        speed = originalSpeed;
        isSlowed = false;
    }


    // 타겟 추격
    void MoveTowardsTarget()
    {
        if (currentTarget == null)
            return;

        Vector3 direction = (currentTarget.transform.position - transform.position).normalized;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        Quaternion targetRotation = Quaternion.Euler(0, 0, angle);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

        if (Vector2.Distance(transform.position, currentTarget.transform.position) > attackRange)
        {
            transform.position += transform.up * speed * Time.deltaTime;
        }
    }

    // 가장 가까운 타겟 찾기
    private GameObject FindNearestTarget()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, detectionRange);
        float minDist = Mathf.Infinity;
        GameObject nearest = null;

        foreach (Collider2D hit in hits)
        {
            float dist = Vector2.Distance(transform.position, hit.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = hit.gameObject;
            }
        }
        return nearest;
    }

    // 피격 처리 
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        hpBar.updateHPBar(currentHealth);
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // 사망 처리
    private void Die()
    {
        Destroy(gameObject);
        hpBar.removeHPBar();
    }

    // 공격 처리
    private void TryAttack()
    {
        if (currentTarget == null) return;

        float distanceToTarget = Vector2.Distance(transform.position, currentTarget.transform.position);

        if (distanceToTarget <= attackRange)
        {
            if (Time.time >= lastAttackTime + attackCooldown)
            {
                if (currentTarget.CompareTag("Player"))
                {
                    var health = currentTarget.GetComponent<PlayerHealthStub>();
                    if (health != null)
                    {
                        health.TakeDamage(damage);
                        Debug.Log($"Zombie attacked Player for {damage} damage!");
                    }
                }

                lastAttackTime = Time.time;
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
