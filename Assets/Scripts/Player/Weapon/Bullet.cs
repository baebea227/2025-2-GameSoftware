using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collider2D)
    {
        Manager.Pool.Despawn(gameObject);
        var otherGo = collider2D.gameObject;
        if (otherGo.TryGetComponent<Zombie>(out var zombie))
        {
            zombie.TakeDamage(10f);
        }
    }
}
