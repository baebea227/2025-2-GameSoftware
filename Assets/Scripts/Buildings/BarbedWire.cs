using UnityEngine;
using System.Collections.Generic;

public class BarbedWire : Buildable
{
    private BarbedWireData wireData;

    private float damageInterval = 1f;  // 내구도 감소 주기 (초)
    private float timer = 0f; // 내구도 감소 타이머
    private List<TestZombie> zombiesInRange = new List<TestZombie>();

    protected override void Awake()
    {
        base.Awake();

        wireData = data as BarbedWireData;
    }
    
    private void Update()
    {
        if (zombiesInRange.Count > 0)
        {
            timer += Time.deltaTime;

            // 구조물 체력 감소
            if (timer >= damageInterval)
            {
                TakeDamage(1);
                Debug.Log($"[BarbedWire] 철조망 내구도 감소: {Hp}");
                timer = 0f;
            }
        }
    }

    // 좀비가 철조망에 닿았을 때
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Zombie"))
        {
            // 좀비 속도 감소
            TestZombie zombie = other.GetComponent<TestZombie>();
            Debug.Log($"[BarbedWire] {zombie.name}이 범위에 들어옴");
            if (zombie != null && !zombiesInRange.Contains(zombie))
            {
                zombiesInRange.Add(zombie);
                zombie.SetSlowed(wireData.slowFactor);

                // 좀비 사망 처리 이벤트 구독
                // zombie.OnZombieDied += HandleZombieDied;
            }
        }
    }

    // 좀비가 철조망에서 벗어났을 때
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Zombie"))
        {
            // 좀비 속도 복구
            TestZombie zombie = other.GetComponent<TestZombie>();
            Debug.Log($"[BarbedWire] {zombie.name}이 범위에서 벗어남");
            if (zombie != null && zombiesInRange.Contains(zombie))
            {
                zombiesInRange.Remove(zombie);
                zombie.SetSlowed(1f);
            }
        }
    }

    // private void HandleZombieDied(TestZombie zombie)
    // {
    //     if (zombiesInRange.Contains(zombie))
    //     {
    //         zombiesInRange.Remove(zombie);
    //         Debug.Log($"[BarbedWire] {zombie.name}가 {id}의 리스트에서 제거됨");
    //     }
    // }

    protected override void DestroyStructure()
    {
        base.DestroyStructure();
        Debug.Log("[BarbedWire] 철조망 파괴됨");
    }
}
