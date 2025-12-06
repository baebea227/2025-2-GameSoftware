using System.Collections;
using UnityEngine;
using Pathfinding;

[RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
public class Zombie : MonoBehaviour
{
    public ZombieStat zombieStat;

    [Header("보스 여부")]
    public bool isBoss = false;

    [Header("SFX")]
    [SerializeField] private AudioClip hitSFX;
    [SerializeField] private AudioClip deathSFX;

    [Header("SFX Volume")]
    [Range(0f, 1f)] public float hitVolume = 0.8f;
    [Range(0f, 1f)] public float deathVolume = 1f;

    // 스탯
    private float health;
    private float currentHealth;
    private float speed;
    private float originalSpeed;
    private float damage;
    private float attackRange;

    // 참조 
    private Animator animator;
    private Rigidbody2D rb;
    private CapsuleCollider2D col;      
    private AIPath aiPath;
    private AIDestinationSetter setter;
    private HPBarInstance hpBar;
    private Transform targetTr;
    private Transform modelTr;

    // 내부 
    private bool isDead = false;
    private bool isAttacking = false;
    private float lastAttackTime = 0f;
    private float attackCooldown = 1.0f;

    private Vector2 lastDir = Vector2.down;

    public ParticleSystem BloodFX;
    public GameObject deathBloodDecalPrefab;

    void OnEnable()
    {
        modelTr = transform.Find("model");
        animator = modelTr.GetComponent<Animator>();

        aiPath = GetComponent<AIPath>();
        setter = GetComponent<AIDestinationSetter>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<CapsuleCollider2D>();      

        rb.simulated = true;
        col.enabled = true;

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0;
        rb.drag = 8f;
        rb.angularDrag = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        if (zombieStat == null)
        {
            Debug.LogError("[Zombie] ZombieStat이 없습니다.");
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

        isDead = false;
        isAttacking = false;

        if (hpBar != null)
            hpBar.removeHPBar();

        hpBar = HPBar.makeHPBar(this, health, currentHealth, new Vector2(0, 1f));

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) targetTr = p.transform;

        animator.SetBool("IsMoving", false);
    }

    void Update()
    {
        if (isDead) return;

        FindPlayer();
        UpdateAnimator();
        HandleAttack();
        ApplyFlip();
    }

    void LateUpdate()
    {
        Vector3 p = transform.position;
        transform.position = new Vector3(p.x, p.y, 0);
        transform.rotation = Quaternion.identity;
    }

    private void FindPlayer()
    {
        if (isAttacking) return;

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        targetTr = p != null ? p.transform : null;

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

        if (!isBoss)
        {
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
    }

    private void ApplyFlip()
    {
        if (!isBoss) return;

        float vx = aiPath.velocity.x;

        if (Mathf.Abs(vx) > 0.01f)
        {
            Vector3 sc = modelTr.localScale;
            sc.x = (vx < 0 ? -1 : 1);
            modelTr.localScale = sc;
        }
        else if (targetTr != null)
        {
            float dx = targetTr.position.x - transform.position.x;
            if (Mathf.Abs(dx) > 0.01f)
            {
                Vector3 sc = modelTr.localScale;
                sc.x = (dx < 0 ? -1 : 1);
                modelTr.localScale = sc;
            }
        }
    }

    private void HandleAttack()
    {
        if (isDead || isAttacking || targetTr == null) return;

        Vector2 diff = (Vector2)targetTr.position - (Vector2)transform.position;
        float distSqr = diff.sqrMagnitude;
        float rangeSqr = attackRange * attackRange;

        if (distSqr <= rangeSqr && Time.time >= lastAttackTime + attackCooldown)
            StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        if (isDead || targetTr == null)
        {
            isAttacking = false;
            yield break;
        }

        isAttacking = true;
        aiPath.canMove = false;

        if (!isBoss)
            animator.SetTrigger("Attack");
        else
            animator.Play("Attack_Right", 0, 0f);

        float hitDelay = 0.25f;
        float t = 0f;
        float rangeSqr = attackRange * attackRange;

        while (t < hitDelay)
        {
            if (isDead || targetTr == null)
            {
                isAttacking = false;
                aiPath.canMove = true;
                yield break;
            }

            Vector2 diff = (Vector2)targetTr.position - (Vector2)transform.position;
            if (diff.sqrMagnitude > rangeSqr)
            {
                isAttacking = false;
                aiPath.canMove = true;
                yield break;
            }

            t += Time.deltaTime;
            yield return null;
        }

        if (!isDead && targetTr != null)
        {
            PlayerStats p = targetTr.GetComponent<PlayerStats>();
            if (p != null)
                p.TakeDamage(damage);
        }

        float recover = 0.35f;
        t = 0f;
        while (t < recover)
        {
            if (isDead)
            {
                isAttacking = false;
                yield break;
            }
            t += Time.deltaTime;
            yield return null;
        }

        isAttacking = false;
        lastAttackTime = Time.time;
        if (!isDead)
            aiPath.canMove = true;
    }

    public void TakeDamage(float dmg)
    {
        if (isDead) return;

        if (hitSFX != null)
            AudioSource.PlayClipAtPoint(hitSFX, transform.position, hitVolume);

        currentHealth -= dmg;

        if (BloodFX != null)
        {
            ParticleSystem fx = Instantiate(BloodFX, transform.position, Quaternion.identity);
            fx.Play();
            Destroy(fx.gameObject, 0.5f);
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

        if (!isBoss)
            animator.SetTrigger("Die");
        else
            animator.Play("Death_Right");

        if (deathSFX != null)
            AudioSource.PlayClipAtPoint(deathSFX, transform.position, deathVolume);

        if (hpBar != null)
            hpBar.removeHPBar();

        if (deathBloodDecalPrefab != null)
        {
            Quaternion rot = Quaternion.Euler(0, 0, Random.Range(0f, 360f));
            Instantiate(
                deathBloodDecalPrefab,
                new Vector3(transform.position.x, transform.position.y, 0.1f),
                rot
            );
        }

        rb.simulated = false;
        col.enabled = false;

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

        if (!isDead)
            aiPath.maxSpeed = newSpeed;
    }
}
