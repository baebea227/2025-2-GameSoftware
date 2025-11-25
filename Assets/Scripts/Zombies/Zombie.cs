using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

[RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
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

    public ParticleSystem BloodFX;
    public GameObject deathBloodDecalPrefab;

    void OnEnable()
    {
        Transform modelTr = transform.Find("model");

        if (modelTr == null)
        {
            animator = GetComponentInChildren<Animator>();
            if (animator == null)
            {
                Debug.LogError("[Zombie] 'model' 오브젝트도 없고 Animator도 없습니다.");
                return;
            }
        }
        else
        {
            animator = modelTr.GetComponent<Animator>();
            if (animator == null)
            {
                animator = modelTr.GetComponentInChildren<Animator>();
                if (animator == null)
                {
                    Debug.LogError("[Zombie] 'model' 아래에 Animator가 없습니다.");
                    return;
                }
            }
        }

        aiPath = GetComponent<AIPath>();
        if (aiPath == null)
        {
            Debug.LogError("[Zombie] AIPath 컴포넌트가 없습니다.");
            return;
        }

        setter = GetComponent<AIDestinationSetter>();
        if (setter == null)
        {
            Debug.LogError("[Zombie] AIDestinationSetter 컴포넌트가 없습니다.");
            return;
        }

        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError("[Zombie] Rigidbody2D 컴포넌트가 없습니다.");
            return;
        }

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0;
        rb.drag = 8f;
        rb.angularDrag = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        if (zombieStat == null)
        {
            Debug.LogError("[Zombie] zombieStat이 설정되지 않았습니다.");
            return;
        }

        health = zombieStat.Health;
        currentHealth = health;
        speed = zombieStat.Speed;
        originalSpeed = speed;
        damage = zombieStat.Damage;
        attackRange = zombieStat.AttackRange;

        aiPath.maxSpeed = speed;
        aiPath.canMove = true;
        aiPath.enableRotation = false;
        aiPath.slowWhenNotFacingTarget = false;

        isDead = false;
        isAttacking = false;

        if (hpBar != null)
            hpBar.removeHPBar();

        hpBar = HPBar.makeHPBar(this, health, currentHealth, new Vector2(0, 1f));

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Vector2 dir = ((Vector2)player.transform.position - (Vector2)transform.position).normalized;
            if (dir.sqrMagnitude > 0.01f) lastDir = dir;
        }
        else
        {
            lastDir = Vector2.down;
        }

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

        // 혹시 컴포넌트 누락/초기화 순서 꼬이면 여기서 재확보
        if (setter == null) setter = GetComponent<AIDestinationSetter>();
        if (aiPath == null) aiPath = GetComponent<AIPath>();

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        targetTr = p != null ? p.transform : null;

        // setter 없으면 그냥 타겟만 갱신하고 끝 (NRE 방지)
        if (setter != null)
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
        // 타겟 사라졌으면 공격 시작도 안 함
        if (targetTr == null)
        {
            isAttacking = false;
            yield break;
        }

        isAttacking = true;
        aiPath.canMove = false;

        // 공격 방향 계산
        if (targetTr != null)
        {
            Vector2 dir = ((Vector2)targetTr.position - (Vector2)transform.position).normalized;
            if (dir.sqrMagnitude > 0.01f) lastDir = dir;
        }

        animator.SetFloat("MoveX", lastDir.x);
        animator.SetFloat("MoveY", lastDir.y);
        animator.SetTrigger("Attack");

        // 공격 모션 중 targetTr가 null 되면 종료
        yield return new WaitForSeconds(0.25f);
        if (isDead || targetTr == null)
        {
            isAttacking = false;
            yield break;
        }

        // 데미지 적용
        PlayerStats p = targetTr.GetComponent<PlayerStats>();
        if (p != null)
            p.TakeDamage(damage);

        // 후딜레이
        yield return new WaitForSeconds(0.35f);

        isAttacking = false;
        lastAttackTime = Time.time;

        if (!isDead)
            aiPath.canMove = true;
    }


    public void TakeDamage(float dmg)
    {
        if (isDead) return;

        currentHealth -= dmg;

        if (BloodFX != null)
        {
            ParticleSystem fx = Instantiate(BloodFX, transform.position, Quaternion.identity);
            fx.Play();
            Destroy(fx.gameObject, 0.5f); // 파티클 끝나면 제거
        }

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
        
        if (deathBloodDecalPrefab != null)
        {
            Quaternion rot = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            Instantiate(
                deathBloodDecalPrefab,
                new Vector3(transform.position.x, transform.position.y, 0.1f),
                rot
            );
        }

        Manager.Flow.EnemyDied();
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
