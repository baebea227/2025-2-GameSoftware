using UnityEngine;

public abstract class Building : MonoBehaviour
{
    [SerializeField] protected BuildingData data;

    public string Name => data.buildingName;
    public int BuildCost => data.buildCost;
    public Vector2 pivotOffset => data.pivotOffset;

    protected SpriteRenderer spriteRenderer;

    protected virtual void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    protected virtual void OnZombieEnter(Collider2D other)
    {
        Debug.Log($"[Building] 좀비가 {Name}에 닿음");
    }

    protected virtual void OnZombieExit(Collider2D other)
    {
        Debug.Log($"[Building] 좀비가 {Name}에서 벗어남");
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
        Debug.Log($"[Building] {Name} 제거됨");
        Destroy(gameObject);
    }
}
