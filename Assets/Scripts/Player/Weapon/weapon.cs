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
    private PoolManager poolManager;
    public Transform orbitcenter;
    public Transform childTransform;
    public float radius = 1f;
    public float bullet_speed = 10f;
    SpriteRenderer sr;
    Vector3 child_pos;


    void Awake()
    {
        poolManager = new PoolManager();
        sr = childTransform.GetComponent<SpriteRenderer>();
        child_pos = childTransform.localPosition;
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

    public void Shoot(Vector2 MousePosition)
    {
        pos = this.gameObject.transform.position;
        dir =  this.gameObject.transform.right; 
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        Quaternion rot = this.gameObject.transform.rotation;
        Bullet = poolManager.Spawn(BulletPrepeb, pos, rot);
        Rigidbody2D rd = Bullet.GetComponent<Rigidbody2D>();
        Debug.Log("총을 쐈습니다.");
        rd.velocity = dir * bullet_speed;
    }
}
