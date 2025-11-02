using UnityEngine;

public class PlayerHealthStub : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        Debug.Log($"[TEST] Player took {damage} damage! Remaining HP: {currentHealth}");

        if (currentHealth <= 0)
        {
            Debug.Log("[TEST] Player died!");
            Destroy(gameObject);
        }
    }
}
