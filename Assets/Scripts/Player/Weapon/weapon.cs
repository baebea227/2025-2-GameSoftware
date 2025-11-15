using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public GameObject BulletPrepeb;
    private GameObject Bullet;
    private Vector2 pos;
    private Vector2 dir;
    private PoolManager poolManager;
    public float bullet_speed = 10f;

    void Awake()
    {
        poolManager = new PoolManager();
    }
    public void Shoot(Vector2 MousePosition)
    {
        pos = this.gameObject.transform.position;
        dir = (MousePosition - pos).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        Quaternion rot = Quaternion.Euler(0, 0, angle);
        Bullet = poolManager.Spawn(BulletPrepeb, pos, rot);
        Rigidbody2D rd = Bullet.GetComponent<Rigidbody2D>();
        Debug.Log("총을 쐈습니다.");
        rd.velocity = dir * bullet_speed;
    }
}
