using UnityEngine;
using System.Collections.Generic;

public class BarbedWire : Buildable
{
    private BarbedWireData wireData;

    private float damageInterval = 1f;  // 내구도 감소 주기 (초)
    private float timer = 0f; // 내구도 감소 타이머
    private List<TestZombie> zombiesInZone = new List<TestZombie>();

    protected override void Awake()
    {
        base.Awake();

        wireData = data as BarbedWireData;
        if (wireData == null)
        {
            Debug.LogError($"{name}: 잘못된 데이터 타입! BarbedWireData가 필요합니다.");
        }
    }
    
    private void Update()
    {
        if (zombiesInZone.Count > 0)
        {
            timer += Time.deltaTime;

            // 구조물 체력 감소
            if (timer >= damageInterval)
            {
                TakeDamage(1);
                Debug.Log($"철조망 내구도: {Hp}");
                timer = 0f;
            }
        }
    }

    // 좀비가 철조망에 닿았을 때 호출
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (wireData == null) return;

        if (other.CompareTag("Zombie"))
        {
            TestZombie zombie = other.GetComponent<TestZombie>();
            // 좀비 속도 감소
            if (zombie != null && !zombiesInZone.Contains(zombie))
            {
                zombiesInZone.Add(zombie);
                zombie.SetSlowed(wireData.slowFactor);
            }
        }
    }

    // 좀비가 철조망에서 벗어났을 때 호출
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Zombie"))
        {
            // 좀비 속도 원래대로 복구
            TestZombie zombie = other.GetComponent<TestZombie>();
            if (zombie != null && zombiesInZone.Contains(zombie))
            {
                zombiesInZone.Remove(zombie);
                zombie.SetSlowed(1f);
            }
        }
    }

    protected override void DestroyStructure()
    {
        base.DestroyStructure();
        Debug.Log("철조망이 부서졌습니다!");
    }
}
