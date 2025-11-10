using UnityEngine;
using System.Collections.Generic;

public class FlameTower : Buildable
{
    private FlameTowerData towerData;

    private float fireCooldown = 0f;
    private CircleCollider2D rangeCollider;
    private List<Zombie> zombiesInRange = new List<Zombie>();

    private GameObject flameObject;
    private Animator flameAnimator;

    protected override void Awake()
    {
        base.Awake();

        towerData = data as FlameTowerData;

        rangeCollider = GetComponent<CircleCollider2D>();
        rangeCollider.isTrigger = true;
        rangeCollider.radius = towerData.range;

        flameAnimator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        // 불꽃 애니메이션 제어
        bool hasTarget = zombiesInRange.Count > 0;
        if (flameAnimator != null)
            flameAnimator.SetBool("IsFlaming", hasTarget);

        // 공격 쿨다운 타이머 갱신
        if (fireCooldown > 0f)
            fireCooldown -= Time.deltaTime;

        // 가장 가까운 좀비 탐색 및 범위 공격
        if (fireCooldown <= 0f && zombiesInRange.Count > 0)
        {
            Zombie target = GetTarget();
            
            if (target != null)
            {
                List<Zombie> targets = GetZombiesInCone(target, towerData.coneAngle);
                SplashAttack(targets);
                fireCooldown = 1f / towerData.fireRate;
            }
        }
    }

    private void SplashAttack(List<Zombie> targets)
    {
        foreach (var zombie in targets)
        {
            zombie.TakeDamage(towerData.damage);
            Debug.Log($"[FlameTower] {zombie.name}에게 {towerData.damage} 데미지 (부채꼴 범위)");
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
                zombiesInRange.Remove(zombie);
                Debug.Log($"[FlameTower] null Zombie가 {Id}의 리스트에서 제거됨");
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

    /// 좀비가 공격 범위에 들어왔을 때
    protected override void OnZombieEnter(Collider2D other)
    {
        Zombie zombie = other.GetComponent<Zombie>();
        if (zombie == null)
        {
            Debug.LogError("[FlameTower] OnTriggerEnter2D()에서 zombie가 null입니다");
        }
        else if (!zombiesInRange.Contains(zombie))
        {
            zombiesInRange.Add(zombie);
            Debug.Log($"[FlameTower] 좀비 {zombie.name} 범위 진입");

            // 불꽃 애니메이션 시작
            if (flameAnimator != null)
                flameAnimator.SetBool("IsFlaming", true);

            // 좀비 사망 처리 이벤트 구독
            // zombie.OnZombieDied += HandleZombieDied;
        }
    }


    // 좀비가 공격 범위에서 벗어났을 때
    protected override void OnZombieExit(Collider2D other)
    {
        base.OnZombieExit(other);

        Zombie zombie = other.GetComponent<Zombie>();
        if (zombie != null && zombiesInRange.Contains(zombie))
        {
            zombiesInRange.Remove(zombie);
            Debug.Log($"[FlameTower] 좀비 {zombie.name} 범위 이탈");
        }

        // 불꽃 애니메이션 제어
        if (zombiesInRange.Count == 0 && flameAnimator != null)
            flameAnimator.SetBool("IsFlaming", false);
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

    // private void HandleZombieDied(TestZombie zombie)
    // {
    //     if (zombiesInRange.Contains(zombie))
    //     {
    //         zombiesInRange.Remove(zombie);
    //         Debug.Log($"[FlameTower] {zombie.name}가 {id}의 리스트에서 제거됨");
    //     }
    // }
}
