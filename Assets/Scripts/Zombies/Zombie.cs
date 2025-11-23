using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Zombie : MonoBehaviour
{
    public ZombieStat zombieStat;

    private float health;
    private float speed;
    private float originalSpeed;
    private float damage;
    private float currentHealth;
    private float attackRange;
    private float rotationSpeed;

    private HPBarInstance hpBar;

    private float lastAttackTime = 0f;
    private float attackCooldown = 1.0f;

    private string targetTag = "Player";
    private GameObject currentTarget;

    public float detectionRange = 5f;

    private Animator animator;

    private AIPath aiPath;
    private AIDestinationSetter setter;

    private float searchInterval = 0.3f;
    private float lastSearchTime = 0f;

    private float attackBuffer = 0.15f;

    void OnEnable()
    {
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

        aiPath = GetComponent<AIPath>();
        setter = GetComponent<AIDestinationSetter>();

        if (aiPath != null)
        {
            aiPath.maxSpeed = speed;
            aiPath.canMove = true;

            aiPath.slowWhenNotFacingTarget = false;
            aiPath.pickNextWaypointDist = 0.2f;
            aiPath.repathRate = 0.3f;

            aiPath.endReachedDistance = attackRange;
        }
    }

    void Update()
    {
        if (Time.time - lastSearchTime >= searchInterval)
        {
            currentTarget = FindNearestPlayer();
            setter.target = currentTarget != null ? currentTarget.transform : null;
            lastSearchTime = Time.time;
        }

        UpdateAnimator();
        HandleStoppingDistance();
    }

    void LateUpdate()
    {
        transform.rotation = Quaternion.identity;
    }

    private void HandleStoppingDistance()
    {
        if (aiPath == null || setter.target == null)
            return;

        float dist = Vector2.Distance(transform.position, setter.target.position);

        bool inAttackRange = dist <= (attackRange + attackBuffer);

        if (inAttackRange)
        {
            aiPath.canMove = false;
            TryAttack();
        }
        else
        {
            aiPath.canMove = true;
        }
    }

    private void UpdateAnimator()
    {
        if (animator == null || aiPath == null) return;

        if (animator.GetCurrentAnimatorStateInfo(0).IsTag("Attack"))
            return;

        Vector2 vel = aiPath.desiredVelocity;

        bool isMoving = vel.sqrMagnitude > 0.02f;
        animator.SetBool("IsMoving", isMoving);

        if (isMoving)
        {
            animator.SetFloat("MoveX", vel.normalized.x);
            animator.SetFloat("MoveY", vel.normalized.y);
        }
    }

    private GameObject FindNearestPlayer()
    {
        GameObject[] players;

        try { players = GameObject.FindGameObjectsWithTag(targetTag); }
        catch { return null; }

        float minDist = Mathf.Infinity;
        GameObject nearest = null;

        foreach (var player in players)
        {
            float dist = Vector2.Distance(transform.position, player.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = player;
            }
        }

        return nearest;
    }

    // 철조물 등에서 호출 — 감속 적용
    public void SetSlowed(float slowFactor)
    {
        float newSpeed = originalSpeed * Mathf.Clamp(slowFactor, 0f, 1f);

        speed = newSpeed;

        if (aiPath != null)
            aiPath.maxSpeed = newSpeed;
    }

    // 원래 속도로 복구 (철조물 벗어날 때 호출)
    public void ResetSpeed()
    {
        speed = originalSpeed;

        if (aiPath != null)
            aiPath.maxSpeed = originalSpeed;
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
        if (setter.target == null) return;

        float dist = Vector2.Distance(transform.position, setter.target.position);

        if (dist <= attackRange + attackBuffer && Time.time >= lastAttackTime + attackCooldown)
        {
            animator.SetTrigger("Attack");
            lastAttackTime = Time.time;
        }
    }

    public void ApplyAttackDamage()
    {
        if (setter.target == null) return;

        var playerStats = setter.target.GetComponent<PlayerStats>();
        if (playerStats != null)
            playerStats.TakeDamage(damage);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
