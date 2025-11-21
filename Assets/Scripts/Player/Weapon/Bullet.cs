using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{   
    public float damage;

    private void OnTriggerEnter2D(Collider2D collider2D)
    {
        var otherGo = collider2D.gameObject;
        if (otherGo.TryGetComponent<Zombie>(out var zombie))
        {
            Manager.Pool.Despawn(gameObject);
            zombie.TakeDamage(damage);
        }
        else if (otherGo.CompareTag("Border"))
        {
            Manager.Pool.Despawn(gameObject);
        }
    }
}
