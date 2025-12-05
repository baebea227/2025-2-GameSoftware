// 20223085 배상혁

using UnityEngine;

public class RotateGun : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    public void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Rotate(Zombie target)
    {
        Vector2 targetDir = (target.transform.position - transform.position).normalized;
        float angle = Mathf.Atan2(targetDir.y, targetDir.x) * Mathf.Rad2Deg;

        float zAngle = (angle + 360f) % 360f;
        if (zAngle > 90f && zAngle < 270f)
            spriteRenderer.flipY = true;
        else
            spriteRenderer.flipY = false;

        Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle);
        
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            Time.deltaTime * 10f
        );
    }
}
