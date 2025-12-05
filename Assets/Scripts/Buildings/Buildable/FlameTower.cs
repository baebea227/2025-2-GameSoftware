// 20223085 배상혁

using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UIElements;

public class FlameTower : Building
{
    private float fireCooldown = 0f;
    private CircleCollider2D rangeCollider;
    private List<Zombie> zombiesInRange = new List<Zombie>();
    private List<Zombie> toRemove = new List<Zombie>();

    private RotateGun rotateGun;

    private Animator flameAnimator;

    private TowerRuntimeStats Stats => UpgradeManager.Instance.currentFlameStats;
    private float coneAngle = 80;

    public AudioSource audioSource;

    protected override void Awake()
    {
        base.Awake();

        rangeCollider = GetComponent<CircleCollider2D>();
        rangeCollider.isTrigger = true;
        rangeCollider.radius = Stats.range;

        flameAnimator = GetComponentInChildren<Animator>();

        rotateGun = GetComponentInChildren<RotateGun>();
    }

    private void Update()
    {
        // 불꽃 애니메이션 제어
        bool hasTarget = zombiesInRange.Count > 0;
        flameAnimator.SetBool("IsFlaming", hasTarget);

        HandleAttackSound(hasTarget);

        // 공격 쿨다운 타이머 갱신
        if (fireCooldown > 0f)
            fireCooldown -= Time.deltaTime;

        Zombie target = GetTarget();
        if(target != null) rotateGun.Rotate(target);

        // 가장 가까운 좀비 탐색 및 범위 공격
        if (fireCooldown <= 0f && zombiesInRange.Count > 0)
        {            
            if (target != null)
            {
                List<Zombie> targets = GetZombiesInCone(target, coneAngle);
                SplashAttack(targets);
                fireCooldown = 1f / Stats.fireRate;
            }
        }

        // 리스트에서 제거할 좀비들 처리
        if (toRemove.Count > 0)
        {
            foreach (var z in toRemove)
            {
                zombiesInRange.Remove(z);
            }
            toRemove.Clear();
        }
    }

    private void SplashAttack(List<Zombie> targets)
    {
        foreach (var zombie in targets)
        {
            zombie.TakeDamage(Stats.damage);
            Debug.Log($"[FlameTower] {zombie.name}에게 {Stats.damage} 데미지");
        }
    }

    /// 범위 내에서 가장 가까운 좀비를 타겟으로 선택
    private Zombie GetTarget()
    {
        Zombie closest = null;
        float minDist = Mathf.Infinity;

        foreach (var zombie in zombiesInRange)
        {
            if (zombie == null) {
                toRemove.Add(zombie);
                Debug.Log($"[FlameTower] null 좀비 리스트에서 제거");
            }

            float dist = Vector2.Distance(transform.position, zombie.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = zombie;
            }
        }

        return closest;
    }

     // target 기준 부채꼴 범위 탐색
    private List<Zombie> GetZombiesInCone(Zombie target, float coneAngle)
    {
        List<Zombie> zombiesInCone = new List<Zombie>();
        Vector2 targetDir = (target.transform.position - transform.position).normalized;

        foreach (var zombie in zombiesInRange)
        {
            if (zombie == null) continue;

            Vector2 dirToZombie = (zombie.transform.position - transform.position).normalized;
            float angle = Vector2.Angle(targetDir, dirToZombie);

            if (angle <= coneAngle / 2f)
            {
                zombiesInCone.Add(zombie);
            }
        }
        return zombiesInCone;
    }

    /// 좀비가 공격 범위에 들어왔을 때
    protected override void OnZombieEnter(Collider2D other)
    {
        Zombie zombie = other.GetComponent<Zombie>();

        zombiesInRange.Add(zombie);

        // 불꽃 애니메이션 시작
        if (flameAnimator != null)
            flameAnimator.SetBool("IsFlaming", true);
    }


    // 좀비가 공격 범위에서 벗어났을 때
    protected override void OnZombieExit(Collider2D other)
    {
        base.OnZombieExit(other);

        Zombie zombie = other.GetComponent<Zombie>();
        zombiesInRange.Remove(zombie);

        // 불꽃 애니메이션 제어
        if (zombiesInRange.Count == 0 && flameAnimator != null)
            flameAnimator.SetBool("IsFlaming", false);
    }

    private void HandleAttackSound(bool isAttacking)
    {
        if (isAttacking)
        {
            // 공격 중인데 소리가 안 나고 있다면 재생
            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }
        else
        {
            // 공격이 멈췄는데 소리가 나고 있다면 정지
            if (audioSource.isPlaying)
            {
                audioSource.Stop();
            }
        }
    }
}
