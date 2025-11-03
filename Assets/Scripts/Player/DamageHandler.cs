using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class DamageHandler : MonoBehaviour
{
    [SerializeField] private float baseDamage = 10f;
    // 플레이어가 Enemy 태그를 가진 물체에 닿으면 대미지를 입음
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            PlayerStats stats = GetComponent<PlayerStats>();
            if (stats != null)
            {
                stats.TakeDamage(baseDamage);
            }
        }
    }
}
