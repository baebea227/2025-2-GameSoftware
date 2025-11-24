using UnityEngine;

public abstract class Obstacle : MonoBehaviour
{
    [SerializeField] protected ObstacleData data;

    public string Name => data.obstacleName;
    public int BuildCost => data.buildCost;

    protected virtual void OnZombieEnter(Collider2D other)
    {
        Debug.Log($"[Buildable] 좀비가 {Name}에 닿음");
    }

    protected virtual void OnZombieExit(Collider2D other)
    {
        Debug.Log($"[Buildable] 좀비가 {Name}에서 벗어남");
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
        Debug.Log($"[Obstacle] {Name} 제거됨");
        Destroy(gameObject);
    }
}
