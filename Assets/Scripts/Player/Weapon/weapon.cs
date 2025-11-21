using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms.GameCenter;

public class Weapon : MonoBehaviour
{
    public GameObject BulletPrepeb;
    private GameObject Bullet;
    private Vector2 pos;
    private Vector2 dir;
    public Transform orbitcenter;
    public Transform childTransform;
    public float radius = 1f;
    public float bullet_speed = 10f;
    public Animator anim;
    SpriteRenderer sr;



    void Awake()
    {
        sr = childTransform.GetComponent<SpriteRenderer>();
    }
    void Update()
    {
        Vector2 mouseScreen = Mouse.current.position.ReadValue();
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(
            new Vector3(mouseScreen.x, mouseScreen.y, 0f)
        );
        mouseWorld.z = 0f;

        Vector3 center = orbitcenter.position;
        Vector3 dir = (mouseWorld - center).normalized;

        //궤도 위에 위치
        transform.position = center + dir * radius;
        Vector3 localPos = orbitcenter.InverseTransformPoint(transform.position);
        if(localPos.x > 0f)
        {
            sr.flipY = false;
        }
        else if(localPos.x <= 0f)
        {
            sr.flipY = true;
        }
        //마우스 쪽으로 회전
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    public void Shoot()
    {
        pos = this.gameObject.transform.position;
        dir =  this.gameObject.transform.right; 
        Quaternion rot = transform.rotation * Quaternion.Euler(0f, 0f, 270f);
        Bullet = Manager.Pool.Spawn(BulletPrepeb, pos, rot);
        Rigidbody2D rd = Bullet.GetComponent<Rigidbody2D>();
        rd.velocity = dir * bullet_speed;
        anim.SetTrigger("isShoot");
    }
}
