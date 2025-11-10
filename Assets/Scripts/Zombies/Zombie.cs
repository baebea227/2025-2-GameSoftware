using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Zombie : MonoBehaviour
{
    public ZombieStat zombieStat;

    private float health;
    private float speed;
    private float damage;
    private float currentHealth;
    private float attackRange;
    private float rotationSpeed;

    private HPBarInstance hpBar;

    private float lastAttackTime = 0f;
    private float attackCooldown = 1.0f;

    // 탐지 우선순위: Player > Building > Engine
    public string[] targetTags = { "Player", "Building", "Engine" };
    private GameObject currentTarget;
    public GameObject engine;

    public float detectionRange = 5f;

    private bool isSlowed = false;
    private float originalSpeed;

    private Rigidbody2D rb;

    // 탐색 주기
    private float searchInterval = 0.5f;
    private float lastSearchTime = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        if (zombieStat != null)
        {
            health = zombieStat.Health;
            speed = zombieStat.Speed;
            damage = zombieStat.Damage;
            currentHealth = health;
            detectionRange = zombieStat.DetectionRange;
            attackRange = zombieStat.AttackRange;
            rotationSpeed = zombieStat.RotationSpeed;
        }

        originalSpeed = speed;
        currentTarget = engine;
        hpBar = HPBar.makeHPBar(this, health, currentHealth);
    }

    void Update()
    {
        // 일정 주기마다 탐색
        if (Time.time - lastSearchTime >= searchInterval)
        {
            GameObject nearest = FindNearestTarget();
            if (nearest != null)
                currentTarget = nearest;

            lastSearchTime = Time.time;
        }
    }

    void FixedUpdate()
    {
        MoveTowardsTarget();
        TryAttack();
    }

    // 둔화 적용
    public void SetSlowed(float slowFactor, float sec = 2f)
    {
        if (isSlowed) return;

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

    // 이동 처리
    void MoveTowardsTarget()
    {
        if (currentTarget == null)
        {
            rb.velocity = Vector2.zero;
            return;
        }

        Vector2 direction = (currentTarget.transform.position - transform.position).normalized;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        Quaternion targetRotation = Quaternion.Euler(0, 0, angle);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.fixedDeltaTime
        );

        float distance = Vector2.Distance(transform.position, currentTarget.transform.position);

        if (distance > attackRange)
            rb.velocity = direction * speed;
        else
            rb.velocity = Vector2.zero;
    }

    // 주변 타겟 탐색 
    private GameObject FindNearestTarget()
    {
        float minDist = Mathf.Infinity;
        GameObject nearest = null;

        foreach (string tag in targetTags)
        {
            GameObject[] taggedObjects;
            try
            {
                taggedObjects = GameObject.FindGameObjectsWithTag(tag);
            }
            catch
            {
                continue;
            }

            foreach (GameObject obj in taggedObjects)
            {
                if (obj == gameObject) continue;

                float dist = Vector2.Distance(transform.position, obj.transform.position);
                if (dist < minDist && dist <= detectionRange)
                {
                    minDist = dist;
                    nearest = obj;
                }
            }

            // 해당 태그에서 탐지되면 즉시 반환 (우선순위 반영)
            if (nearest != null)
                return nearest;
        }

        // 아무것도 못 찾았을 경우
        return null;
    }

    // 피격 처리
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if (hpBar != null) hpBar.updateHPBar(currentHealth);
        if (currentHealth <= 0)
            Die();
    }

    private void Die()
    {
        Destroy(gameObject);
        if (hpBar != null) hpBar.removeHPBar();
    }

    // 공격 처리
    private void TryAttack()
    {
        if (currentTarget == null) return;

        float distanceToTarget = Vector2.Distance(transform.position, currentTarget.transform.position);

        if (distanceToTarget <= attackRange && Time.time >= lastAttackTime + attackCooldown)
        {
            if (currentTarget.CompareTag("Player"))
            {
                var playerStats = currentTarget.GetComponent<PlayerStats>();
                if (playerStats != null)
                {
                    playerStats.TakeDamage(damage);
                    Debug.Log($"데미지를 입힘 {damage} ");
                }
                else
                {
                    Debug.LogWarning("Player target has no PlayerStats component!");
                }
            }

            lastAttackTime = Time.time;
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
