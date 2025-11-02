using UnityEngine;
using System.Collections.Generic;

public class FlameTower : Buildable
{
    private FlameTowerData towerData;

    private float fireCooldown = 0f;
    private CircleCollider2D rangeCollider;
    private List<TestZombie> zombiesInRange = new List<TestZombie>();

    protected override void Awake()
    {
        base.Awake();

        towerData = data as FlameTowerData;

        rangeCollider = GetComponent<CircleCollider2D>();
        rangeCollider.isTrigger = true;
        rangeCollider.radius = towerData.range;
    }

    private void Update()
    {
        // 공격 쿨다운 타이머 갱신
        if (fireCooldown > 0f)
            fireCooldown -= Time.deltaTime;

        // 가장 가까운 좀비 탐색 및 범위 공격
        if (fireCooldown <= 0f && zombiesInRange.Count > 0)
        {
            TestZombie target = GetTarget();
            if (target != null)
        {
            List<TestZombie> targets = GetZombiesInCone(target, towerData.coneAngle);
            SplashAttack(targets);
            fireCooldown = 1f / towerData.fireRate;
        }
        }
    }

    private void SplashAttack(List<TestZombie> targets)
    {
        foreach (var zombie in targets)
        {
            zombie.TakeDamage(towerData.damage);
            Debug.Log($"[FlameTower] {zombie.name}에게 {towerData.damage} 데미지 (부채꼴 범위)");
        }
    }

    /// 범위 내에서 가장 가까운 좀비를 타겟으로 선택
    private TestZombie GetTarget()
    {
        TestZombie closest = null;
        float minDist = Mathf.Infinity;

        foreach (var zombie in zombiesInRange)
        {
            if (zombie == null) continue;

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
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Zombie"))
        {
            TestZombie zombie = other.GetComponent<TestZombie>();
            if (zombie == null)
            {
                Debug.LogError("[FlameTower] OnTriggerEnter2D()에서 zombie가 null입니다");
            }
            else if (!zombiesInRange.Contains(zombie))
            {
                zombiesInRange.Add(zombie);
                Debug.Log($"[FlameTower] 좀비 {zombie.name} 범위 진입");

                // 좀비 사망 처리 이벤트 구독
                // zombie.OnZombieDied += HandleZombieDied;
            }
        }
    }


    // 좀비가 공격 범위에서 벗어났을 때
    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Zombie")) return;

        TestZombie zombie = other.GetComponent<TestZombie>();
        if (zombie != null && zombiesInRange.Contains(zombie))
        {
            zombiesInRange.Remove(zombie);
            Debug.Log($"[FlameTower] 좀비 {zombie.name} 범위 이탈");
        }
    }

    // target 기준 부채꼴 범위 탐색
    private List<TestZombie> GetZombiesInCone(TestZombie target, float coneAngle)
    {
        List<TestZombie> zombiesInCone = new List<TestZombie>();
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
