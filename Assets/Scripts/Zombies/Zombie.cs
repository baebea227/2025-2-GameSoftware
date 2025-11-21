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

    // 추적 대상: Player만
    private string targetTag = "Player";
    private GameObject currentTarget;

    public float detectionRange = 5f;

    private float originalSpeed;

    private Rigidbody2D rb;
    private Animator animator;

    private float searchInterval = 0.5f;
    private float lastSearchTime = 0f;

    void OnEnable()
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

        hpBar = HPBar.makeHPBar(this, health, currentHealth);
    }


    void Update()
    {
        if (Time.time - lastSearchTime >= searchInterval)
        {
            currentTarget = FindNearestPlayer();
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
        Vector2 dir;

        if (currentTarget != null)
            dir = (currentTarget.transform.position - transform.position).normalized;
        else
            dir = velocity.sqrMagnitude > 0.01f ? velocity.normalized : Vector2.zero;

        bool isMoving = velocity.sqrMagnitude > 0.01f;

        animator.SetBool("IsMoving", isMoving);
        animator.SetFloat("MoveX", dir.x);
        animator.SetFloat("MoveY", dir.y);
    }

    private GameObject FindNearestPlayer()
    {
        GameObject[] players;

        try { players = GameObject.FindGameObjectsWithTag(targetTag); }
        catch { return null; }

        float minDist = Mathf.Infinity;
        GameObject nearest = null;

        foreach (GameObject player in players)
        {
            if (player == null || player == gameObject) continue;

            float dist = Vector2.Distance(transform.position, player.transform.position);
            if (dist < minDist && dist <= detectionRange)
            {
                minDist = dist;
                nearest = player;
            }
        }

        return nearest;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if (hpBar != null) hpBar.updateHPBar(currentHealth);
        if (currentHealth <= 0) Die();
    }

    private void Die()
    {
        animator.SetTrigger("Die");
        Manager.Flow.EnemyDied();
        Manager.Pool.Despawn(this.gameObject);
        if (hpBar != null) hpBar.removeHPBar();
    }

    private void TryAttack()
    {
        if (currentTarget == null)
        {
            animator.ResetTrigger("Attack");
            return;
        }

        float distanceToTarget = Vector2.Distance(transform.position, currentTarget.transform.position);

        if (distanceToTarget <= attackRange && Time.time >= lastAttackTime + attackCooldown)
        {
            animator.SetTrigger("Attack");

            var playerStats = currentTarget.GetComponent<PlayerStats>();
            if (playerStats != null)
                playerStats.TakeDamage(damage);

            lastAttackTime = Time.time;
        }
        else
        {
            animator.ResetTrigger("Attack");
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
