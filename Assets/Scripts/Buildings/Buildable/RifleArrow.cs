// 20223085 배상혁

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RifleArrow : MonoBehaviour
{
    public float speed = 10f;

    public void Setup(Vector2 targetPos)
    {
        StartCoroutine(ShootTowardsTarget(targetPos));
    }

    private IEnumerator ShootTowardsTarget(Vector2 targetPos)
    {
        Vector2 startPos = transform.position;
        Vector2 dir = (targetPos - startPos).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        while (Vector2.Distance(transform.position, targetPos) > 0.1f)
        {
            float distanceThisFrame = speed * Time.deltaTime;
            
            if (Vector2.Distance(transform.position, targetPos) <= distanceThisFrame)
            {
                transform.position = targetPos;
                break;
            }
            
            transform.Translate(dir * distanceThisFrame, Space.World);

            yield return null;
        }

        Manager.Pool.Despawn(gameObject);
    }
}