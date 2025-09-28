using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Zombie : MonoBehaviour
{
    private int health = 100;
    private int speed = 1;
    private int damage = 10;

    float angle;
    public ZombieStat zombieStat;
    public GameObject target;

    /*    public void TakeDamage(int amount)
    {
        health -= amount;
        Debug.Log($"Zombie took {amount} damage. Current HP: {health}");

        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Zombie died!");
        Destroy(gameObject); 
    }
    */
    void Start()
    {
        if (zombieStat != null)
        {
            health = zombieStat.Health;
            speed = zombieStat.Speed;
            damage = zombieStat.Damage;
        }

        if (target != null)
        {

        }
    }
    
    // Update is called once per frame
    void Update()
    {
        angle = Mathf.Atan2(target.transform.position.y - gameObject.transform.position.y, target.transform.position.x - gameObject.transform.position.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle - 90);
        gameObject.transform.position += gameObject.transform.up * 0.002f * speed;
    }

}
    