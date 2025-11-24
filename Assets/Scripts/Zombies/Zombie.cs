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

    private HPBarInstance hpBar;
    private Rigidbody2D rb;

    private float lastAttackTime = 0f;
    private float attackCooldown = 1.0f;

    private Transform targetTr;

    private bool isAttacking = false;
    private bool isDead = false;

    private Animator animator;
    private AIPath aiPath;
    private AIDestinationSetter setter;

    private Vector2 lastDir = Vector2.down;

    void OnEnable()
    {
        animator = transform.Find("model").GetComponent<Animator>();
        aiPath = GetComponent<AIPath>();
        setter = GetComponent<AIDestinationSetter>();
        rb = GetComponent<Rigidbody2D>();

        // Rigidbody 세팅이 잘못되어 있으면 슬라이딩 발생하므로 여기서 강제 세팅
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0;
        rb.drag = 8f;              // 미끄러짐 완전 방지
        rb.angularDrag = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        // --- 스탯 ---
        health = zombieStat.Health;
        currentHealth = health;
        speed = zombieStat.Speed;
        originalSpeed = speed;
        damage = zombieStat.Damage;
        attackRange = zombieStat.AttackRange;

        // --- AIPath 세팅 ---
        aiPath.maxSpeed = speed;
        aiPath.canMove = true;
        aiPath.enableRotation = false;
        aiPath.slowWhenNotFacingTarget = false;

        isDead = false;
        isAttacking = false;

        if (hpBar != null)
            hpBar.removeHPBar();

        hpBar = HPBar.makeHPBar(this, health, currentHealth, new Vector2(0, 1f));

        // 초기 방향 설정
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Vector2 dir = ((Vector2)player.transform.position - (Vector2)transform.position).normalized;
            if (dir.sqrMagnitude > 0.01f) lastDir = dir;
        }
        else lastDir = Vector2.down;

        animator.SetFloat("MoveX", lastDir.x);
        animator.SetFloat("MoveY", lastDir.y);
        animator.SetBool("IsMoving", false);
    }

    void Update()
    {
        if (isDead) return;

        FindPlayer();
        UpdateAnimator();
        HandleAttack();
    }

    void LateUpdate()
    {
        // z축 잠금
        Vector3 p = transform.position;
        transform.position = new Vector3(p.x, p.y, 0);
        transform.rotation = Quaternion.identity;
    }

    private void FindPlayer()
    {
        if (isAttacking) return;

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        targetTr = p != null ? p.transform : null;
        setter.target = targetTr;
    }

    private void UpdateAnimator()
    {
        if (animator == null || aiPath == null) return;

        if (isAttacking)
        {
            animator.SetBool("IsMoving", false);
            return;
        }

        Vector2 vel = aiPath.velocity;
        bool moving = vel.sqrMagnitude > 0.01f;
        animator.SetBool("IsMoving", moving);

        if (moving)
        {
            lastDir = vel.normalized;
        }
        else if (targetTr != null)
        {
            Vector2 dir = ((Vector2)targetTr.position - (Vector2)transform.position).normalized;
            if (dir.sqrMagnitude > 0.01f) lastDir = dir;
        }

        animator.SetFloat("MoveX", lastDir.x);
        animator.SetFloat("MoveY", lastDir.y);
    }

    private void HandleAttack()
    {
        if (isDead || targetTr == null || isAttacking) return;

        float dist = Vector2.Distance(transform.position, targetTr.position);

        if (dist <= attackRange && Time.time >= lastAttackTime + attackCooldown)
        {
            StartCoroutine(AttackRoutine());
        }
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        aiPath.canMove = false;

        // 공격 방향
        Vector2 dir = ((Vector2)targetTr.position - (Vector2)transform.position).normalized;
        if (dir.sqrMagnitude > 0.01f) lastDir = dir;

        animator.SetFloat("MoveX", lastDir.x);
        animator.SetFloat("MoveY", lastDir.y);
        animator.SetTrigger("Attack");

        yield return new WaitForSeconds(0.25f);

        if (!isDead && targetTr != null)
        {
            PlayerStats p = targetTr.GetComponent<PlayerStats>();
            if (p != null)
                p.TakeDamage(damage);
        }

        yield return new WaitForSeconds(0.35f);

        isAttacking = false;
        lastAttackTime = Time.time;

        if (!isDead) aiPath.canMove = true;
    }

    public void TakeDamage(float dmg)
    {
        if (isDead) return;

        currentHealth -= dmg;

        if (hpBar != null)
            hpBar.updateHPBar(currentHealth);

        if (currentHealth <= 0)
            Die();
    }

    private void Die()
    {
        if (isDead) return;

        isDead = true;
        isAttacking = false;
        aiPath.canMove = false;

        animator.SetBool("IsMoving", false);
        animator.SetTrigger("Die");

        if (hpBar != null)
            hpBar.removeHPBar();

        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        yield return new WaitForSeconds(0.8f);
        Manager.Pool.Despawn(gameObject);
    }

    public void SetSlowed(float slowFactor)
    {
        float newSpeed = originalSpeed * Mathf.Clamp(slowFactor, 0f, 1f);
        speed = newSpeed;

        if (aiPath != null && !isDead)
            aiPath.maxSpeed = newSpeed;
    }
}
