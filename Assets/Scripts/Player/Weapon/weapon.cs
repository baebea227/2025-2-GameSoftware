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
    private GameObject bullet;
    private Vector2 pos;
    private Vector2 dir; 
    public Transform orbitcenter; //웨폰 움직임관련
    public Transform childTransform; //모델 핸들관련
    public WeaponStat stat; //무기 스텟 관련
    public Animator anim; // 애니메이션 핸들 관련
    SpriteRenderer sr;
    private bool canShoot = true;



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
        transform.position = center + dir * stat.radius;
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
        bullet = Manager.Pool.Spawn(BulletPrepeb, pos, rot);
        bullet.TryGetComponent<Bullet>(out var bulletScript);
        bulletScript.damage = stat.damage;
        Rigidbody2D rd = bullet.GetComponent<Rigidbody2D>();
        rd.velocity = dir * stat.bullet_speed;
        anim.SetTrigger("isShoot");
    }

    public void TryShoot()
    {
        if (!canShoot) return;

        Shoot();
        StartCoroutine(FireCoolTime());
    }

        private IEnumerator FireCoolTime()
    {
        canShoot = false;
        yield return new WaitForSeconds(stat.fireInterval);
        canShoot = true;
    }
}
