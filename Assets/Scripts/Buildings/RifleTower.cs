using UnityEngine;
using System.Collections.Generic;

public class RifleTower : Buildable
{
    private RifleTowerData towerData;

    private float fireCooldown = 0f;        // 공격 쿨다운 타이머
    private CircleCollider2D rangeCollider; // 공격 범위 감지용
    private List<TestZombie> zombiesInRange = new List<TestZombie>();

    protected override void Awake()
    {
        base.Awake();

        towerData = data as RifleTowerData;
        if (towerData == null)
        {
            Debug.LogError($"{name}: 잘못된 데이터 타입! RifleTowerData가 필요합니다.");
            return;
        }

        // 공격 범위 Collider 설정
        rangeCollider = GetComponent<CircleCollider2D>();
        if (rangeCollider == null)
        {
            Debug.LogError($"{name}: CircleCollider2D가 없습니다!");
            return;
        }

        rangeCollider.isTrigger = true;
        rangeCollider.radius = towerData.range;
    }

    private void Update()
    {
        if (towerData == null) return;

        // 공격 쿨다운 타이머 갱신
        if (fireCooldown > 0f)
            fireCooldown -= Time.deltaTime;

        // 공격 가능하면 좀비 탐색 및 공격
        if (fireCooldown <= 0f && zombiesInRange.Count > 0)
        {
            TestZombie target = GetTarget();
            if (target != null)
            {
                Attack(target);
                fireCooldown = 1f / towerData.fireRate;
            }
        }
    }

    /// <summary>
    /// 좀비 공격 처리
    /// </summary>
    private void Attack(TestZombie target)
    {
        target.TakeDamage(towerData.damage);
        Debug.Log($"[RifleTower] {target.name}에게 {towerData.damage} 데미지!");
    }

    /// <summary>
    /// 범위 내에서 가장 가까운 좀비를 타겟으로 선택
    /// </summary>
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

    /// <summary>
    /// 좀비가 공격 범위에 들어왔을 때
    /// </summary>
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Zombie")) return;

        TestZombie zombie = other.GetComponent<TestZombie>();
        if (zombie != null && !zombiesInRange.Contains(zombie))
        {
            zombiesInRange.Add(zombie);
            Debug.Log($"[RifleTower] 좀비 {zombie.name} 범위 진입");
        }
    }

    /// <summary>
    /// 좀비가 공격 범위에서 벗어났을 때
    /// </summary>
    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Zombie")) return;

        TestZombie zombie = other.GetComponent<TestZombie>();
        if (zombie != null && zombiesInRange.Contains(zombie))
        {
            zombiesInRange.Remove(zombie);
            Debug.Log($"[RifleTower] 좀비 {zombie.name} 범위 이탈");
        }
    }
}
