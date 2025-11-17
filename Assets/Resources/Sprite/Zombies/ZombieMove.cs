using UnityEngine;

public class ZombieAI4Dir : MonoBehaviour
{
    public Transform target;        // 플레이어나 엔진
    public Animator animator;
    public float moveSpeed = 1.5f;

    void Update()
    {
        if (target == null) return;

        Vector2 dir = target.position - transform.position;

        // 이동이 거의 없으면 Idle
        if (dir.sqrMagnitude < 0.01f)
        {
            animator.Play("Idle");
            return;
        }

        Vector2 moveDir = dir.normalized;

        // 실제 이동
        transform.position += (Vector3)moveDir * moveSpeed * Time.deltaTime;

        // 좌우가 크면 좌우 애니메이션 사용
        if (Mathf.Abs(moveDir.x) > Mathf.Abs(moveDir.y))
        {
            if (moveDir.x > 0)
                animator.Play("Walk_Right");
            else
                animator.Play("Walk_Left");
        }
        else
        {
            if (moveDir.y > 0)
                animator.Play("Walk_Up");
            else
                animator.Play("Walk_Down");
        }
    }
}
