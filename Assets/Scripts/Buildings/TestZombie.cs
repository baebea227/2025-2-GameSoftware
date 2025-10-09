using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// 테스트용 좀비 이동, 속도감소, 데미지피격 처리
public class TestZombie : MonoBehaviour
{
    public float moveSpeed = 3f;

    void Update()
    {
        Vector2 movement = Vector2.zero;

        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            movement.y += 1;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            movement.y -= 1;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            movement.x -= 1;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            movement.x += 1;

        if (movement != Vector2.zero)
        {
            movement.Normalize();
            transform.position += (Vector3)(movement * moveSpeed * Time.deltaTime);
        }
    }

    public void SetSlowed(float slowFactor)
    {
        if (slowFactor != 1)
        {
            Debug.Log($"좀비가 철조망에 걸려 {slowFactor}배 느려졌습니다.");
        }
        else
        {
            Debug.Log("좀비가 철조망에서 벗어나 정상 속도로 돌아왔습니다.");
        }
    }

    public void TakeDamage(int damage)
    {
        Debug.Log($"좀비가 {damage}의 피해를 입었습니다.");
    }
}
