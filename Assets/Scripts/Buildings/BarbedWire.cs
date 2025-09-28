using UnityEngine;

public class BarbedWire : MonoBehaviour
{
    public int durability = 100;       // 철조망 내구도
    public float damageInterval = 1f;  // 내구도 감소 주기 (초)
    private float timer = 0f;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Zombie"))
        {
            // 1) 좀비 속도 감소
            ZombieMovement zombie = other.GetComponent<ZombieMovement>();
            if (zombie != null)
            {
                zombie.SetSlowed(true);  // 속도 감소 적용
            }

            // 2) 일정 주기마다 내구도 감소
            timer += Time.deltaTime;
            if (timer >= damageInterval)
            {
                durability--;
                Debug.Log($"철조망 내구도: {durability}");
                timer = 0f;

                if (durability <= 0)
                {
                    Destroy(gameObject); // 철조망 파괴
                }
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Zombie"))
        {
            // 철조망에서 벗어나면 속도 정상화
            ZombieMovement zombie = other.GetComponent<ZombieMovement>();
            if (zombie != null)
            {
                zombie.SetSlowed(false);
            }
        }
    }
}
