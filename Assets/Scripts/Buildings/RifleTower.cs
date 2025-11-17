using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UIElements;

public class RifleTower : Building
{
    private RifleTowerData towerData;

    private float fireCooldown = 0f;
    private CircleCollider2D rangeCollider;
    private List<Zombie> zombiesInRange = new List<Zombie>();
    private List<Zombie> toRemove = new List<Zombie>();

    public Sprite unLoadedSprite;
    public Sprite loadedSprite;
    private bool isLoaded;

    public GameObject arrowPrefab;
    private RotateGun rotateGun;
    private SpriteRenderer rotateGunSpriteRenderer;

    protected override void Awake()
    {
        base.Awake();
        isLoaded = true;

        towerData = data as RifleTowerData;

        rangeCollider = GetComponent<CircleCollider2D>();
        rangeCollider.isTrigger = true;
        rangeCollider.radius = towerData.range;
        rotateGun = GetComponentInChildren<RotateGun>();
        rotateGunSpriteRenderer = rotateGun.GetComponent<SpriteRenderer>();
        rotateGunSpriteRenderer.sprite = loadedSprite;
    }

    private void Update()
    {
        Zombie target = GetTarget();
        if(target != null) rotateGun.Rotate(target);

        // 공격 쿨다운 타이머 갱신
        if (fireCooldown > 0f)
        {
            fireCooldown -= Time.deltaTime;

            if(fireCooldown <= 0f)
            {
                isLoaded = true;
                rotateGunSpriteRenderer.sprite = loadedSprite;
            }
        }
        
        // 가장 가까운 좀비 탐색 및 공격
        else if (isLoaded && zombiesInRange.Count > 0)
        {
            if (target != null)
            {
                isLoaded = false;
                rotateGunSpriteRenderer.sprite = unLoadedSprite;
                
                Attack(target);
                fireCooldown = 1f / towerData.fireRate;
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

    private void Attack(Zombie target)
    {
        Vector2 spawnPos = transform.position;
        spawnPos.x += 0.015f; spawnPos.y += 0.17f;
        GameObject arrowObj = Manager.Pool.Spawn(arrowPrefab, spawnPos, Quaternion.identity);

        RifleArrow arrow = arrowObj.GetComponent<RifleArrow>();
        arrow.Setup(target.transform.position);
        RotateArrow(target);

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
                toRemove.Add(zombie);
                Debug.Log($"[RifleTower] null 좀비 리스트에서 제거");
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
        zombiesInRange.Add(zombie);
    }


    /// 좀비가 공격 범위에서 벗어났을 때
    protected override void OnZombieExit(Collider2D other)
    {
        base.OnZombieExit(other);

        Zombie zombie = other.GetComponent<Zombie>();
        zombiesInRange.Remove(zombie);
    }

    private void RotateArrow(Zombie target)
    {
        Vector2 targetDir = (target.transform.position - transform.position).normalized;
        float angle = Mathf.Atan2(targetDir.y, targetDir.x) * Mathf.Rad2Deg;
        
        arrowPrefab.transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}
