// 20223085 배상혁

using UnityEngine;

public abstract class Building : MonoBehaviour
{
    protected SpriteRenderer spriteRenderer;

    protected virtual void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    protected virtual void OnZombieEnter(Collider2D other)
    {
        //
    }

    protected virtual void OnZombieExit(Collider2D other)
    {
        //
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Zombie"))
        {
            OnZombieEnter(other);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Zombie"))
        {
            OnZombieExit(other);
        }
    }

    protected virtual void DestroyStructure()
    {
        Destroy(gameObject);
    }
}
