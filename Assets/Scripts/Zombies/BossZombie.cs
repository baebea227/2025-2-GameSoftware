    using System.Collections;
    using UnityEngine;
    using Pathfinding;

    [RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
    public class BossZombie : MonoBehaviour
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

        public ParticleSystem BloodFX;
        public GameObject deathBloodDecalPrefab;

        private SpriteRenderer sr;

        void OnEnable()
        {
            Transform modelTr = transform.Find("model");
            animator = modelTr.GetComponent<Animator>();
            sr = modelTr.GetComponent<SpriteRenderer>();

            aiPath = GetComponent<AIPath>();
            setter = GetComponent<AIDestinationSetter>();
            rb = GetComponent<Rigidbody2D>();

            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 0;
            rb.drag = 8f;
            rb.angularDrag = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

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
            sr.flipX = false; // 기본 오른쪽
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
            if (isAttacking) return;

            Vector2 vel = aiPath.velocity;
            bool moving = vel.sqrMagnitude > 0.01f;
            animator.SetBool("IsMoving", moving);

            // 보스 좀비는 오른쪽 애니메이션만 있으므로 좌우만 체크
            if (moving)
            {
                if (vel.x < 0) sr.flipX = true;   // 왼쪽
                else if (vel.x > 0) sr.flipX = false; // 오른쪽
            }
            else if (targetTr != null)
            {
                Vector2 dir = targetTr.position - transform.position;
                if (dir.x < 0) sr.flipX = true;
                else if (dir.x > 0) sr.flipX = false;
            }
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
            if (targetTr == null)
            {
                isAttacking = false;
                yield break;
            }

            isAttacking = true;
            aiPath.canMove = false;

            // 공격 방향에 따라 flip
            Vector2 dir = targetTr.position - transform.position;
            if (dir.x < 0) sr.flipX = true;
            else if (dir.x > 0) sr.flipX = false;

            animator.SetTrigger("Attack");

            yield return new WaitForSeconds(0.25f);

            if (isDead || targetTr == null)
            {
                isAttacking = false;
                yield break;
            }

            PlayerStats p = targetTr.GetComponent<PlayerStats>();
            if (p != null)
                p.TakeDamage(damage);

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
            animator.SetTrigger("Die");

            if (hpBar != null)
                hpBar.removeHPBar();

            if (deathBloodDecalPrefab != null)
            {
                Quaternion rot = Quaternion.Euler(0, 0, Random.Range(0f, 360f));
                Instantiate(deathBloodDecalPrefab,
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
