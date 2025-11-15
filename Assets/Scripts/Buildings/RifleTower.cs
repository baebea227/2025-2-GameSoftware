using UnityEngine;
using System.Collections.Generic;

public class RifleTower : Buildable
{
    private RifleTowerData towerData;

    private float fireCooldown = 0f;
    private CircleCollider2D rangeCollider;
    private List<Zombie> zombiesInRange = new List<Zombie>();

    public Sprite unLoadedSprite;
    public Sprite loadedSprite;
    private SpriteRenderer spriteRenderer;
    private bool isLoaded;

    public GameObject arrowPrefab;

    protected override void Awake()
    {
        base.Awake();

        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = loadedSprite;
        isLoaded = true;

        towerData = data as RifleTowerData;

        rangeCollider = GetComponent<CircleCollider2D>();
        rangeCollider.isTrigger = true;
        rangeCollider.radius = towerData.range;
    }

    private void Update()
    {
        // 공격 쿨다운 타이머 갱신
        if (fireCooldown > 0f)
        {
            fireCooldown -= Time.deltaTime;

            if(fireCooldown <= 0f)
            {
                isLoaded = true;
                spriteRenderer.sprite = loadedSprite;
            }
        }

        // 가장 가까운 좀비 탐색 및 공격
        else if (isLoaded && zombiesInRange.Count > 0)
        {
            Zombie target = GetTarget();
            if (target != null)
            {
                isLoaded = false;
                spriteRenderer.sprite = unLoadedSprite;
                
                Attack(target);
                fireCooldown = 1f / towerData.fireRate;
            }
        }
    }

    private void Attack(Zombie target)
    {
        Vector2 spawnPos = transform.position;
        spawnPos.y += 0.5f;
        GameObject arrowObj = Manager.Pool.Spawn(arrowPrefab, spawnPos, Quaternion.identity);

        RifleArrow arrow = arrowObj.GetComponent<RifleArrow>();
        arrow.Setup(target.transform.position);

        target.TakeDamage(towerData.damage);
        Debug.Log($"[RifleTower] {target.name}에게 {towerData.damage} 데미지");
    }

    /// 범위 내에서 가장 가까운 좀비를 타겟으로 선택
    private Zombie GetTarget()
    {
        Zombie closest = null;
        float minDist = Mathf.Infinity;

        for (int i = zombiesInRange.Count - 1; i >= 0; i--)
        {
            Zombie zombie = zombiesInRange[i];

            if (zombie == null) {
                zombiesInRange.RemoveAt(i);
                Debug.Log($"[RifleTower] null Zombie가 {Id}의 리스트에서 제거됨");
                continue;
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
        base.OnZombieEnter(other);

        Zombie zombie = other.GetComponent<Zombie>();
        if (zombie == null)
        {
            Debug.LogError("[RifleTower] OnTriggerEnter2D()에서 zombie가 null입니다");
        }
        else if (!zombiesInRange.Contains(zombie))
        {
            zombiesInRange.Add(zombie);
            Debug.Log($"[RifleTower] 좀비 {zombie.name} 범위 진입");

            // 좀비 사망 처리 이벤트 구독
            // zombie.OnZombieDied += HandleZombieDied;
        }
    }


    /// 좀비가 공격 범위에서 벗어났을 때
    protected override void OnZombieExit(Collider2D other)
    {
        base.OnZombieExit(other);

        Zombie zombie = other.GetComponent<Zombie>();
        if (zombie != null && zombiesInRange.Contains(zombie))
        {
            zombiesInRange.Remove(zombie);
            Debug.Log($"[RifleTower] 좀비 {zombie.name} 범위 이탈");
        }
    }

    // private void HandleZombieDied(TestZombie zombie)
    // {
    //     if (zombiesInRange.Contains(zombie))
    //     {
    //         zombiesInRange.Remove(zombie);
    //         Debug.Log($"[RifleTower] {zombie.name}가 {Id}의 리스트에서 제거됨");
    //     }
    // }
}
