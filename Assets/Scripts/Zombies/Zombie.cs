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

    public string[] targetTags = { "Engine", "Player" };
    private GameObject currentTarget;
    public GameObject engine;

    public float detectionRange = 5f;

    private bool isSlowed = false;
    private float originalSpeed;

    private Rigidbody2D rb;

    private Animator animator;   // ← 애니메이터 추가

    private float searchInterval = 0.5f;
    private float lastSearchTime = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        animator = transform.Find("model").GetComponent<Animator>();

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

    public void SetSlowed(float slowFactor)
    {
        isSlowed = true;
        speed = originalSpeed * Mathf.Clamp(slowFactor, 0f, 1f);
    }

    void MoveTowardsTarget()
    {
        if (currentTarget == null)
        {
            rb.velocity = Vector2.zero;
            UpdateAnimator(Vector2.zero);
            return;
        }

        Vector2 direction = (currentTarget.transform.position - transform.position).normalized;

        float distance = Vector2.Distance(transform.position, currentTarget.transform.position);

        if (distance > attackRange)
            rb.velocity = direction * speed;
        else
            rb.velocity = Vector2.zero;

        UpdateAnimator(rb.velocity);
    }

    private void UpdateAnimator(Vector2 velocity)
    {
        // 현재 이동 방향
        Vector2 dir = velocity.normalized;

        // 이동 중인지 체크
        bool isMoving = velocity.sqrMagnitude > 0.01f;

        // Animator 파라미터 전달
        animator.SetBool("IsMoving", isMoving);
        animator.SetFloat("MoveX", dir.x);
        animator.SetFloat("MoveY", dir.y);
    }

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

            if (nearest != null)
                return nearest;
        }

        return null;
    }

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
