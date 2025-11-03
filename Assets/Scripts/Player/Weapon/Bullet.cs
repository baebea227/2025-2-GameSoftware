using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collider2D)
    {
        Manager.Pool.Despawn(gameObject);
        // var otherGo = collision.gameObject;
        // if (otherGo.TryGetComponent<Enemy>(out var enemy))
        // {
        //     enemy.TakeDamege(10f);
        // }
    }

}
