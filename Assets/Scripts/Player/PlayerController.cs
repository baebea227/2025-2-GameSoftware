using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Scripting.APIUpdating;

public class PlayerController : MonoBehaviour
{
    // 플레이어 스펙관련 툴
    [Header("Move")]
    [SerializeField] private float speed = 5f; //플레이어 이동속도

    [Header("Player model Option")]

    private PlayerControls controls;
    public Weapon weapon;
    private Vector2 moveInput;
    private Rigidbody2D rd;
    public Animator anim;
    public Animator weaponAnim;
    private bool canShoot = true;
    public float fireInterval = 1f;

    void Awake()
    {
        rd = GetComponent<Rigidbody2D>();
        controls = new PlayerControls(); //안풋시스템 객체 생성
        controls.Player.Move.performed += onMove;
        controls.Player.Move.canceled += onMoveCanceled;
        // 마우스 입력 받아서 fire 호출
        controls.Player.Fire.performed += onFire;
    }

    private void OnDisable() //플레이어가 off 되면 입력을 더이상 안받게 함
    {
        controls.Player.Disable();
    }
    private void OnEnable() //플레이어가 on 인상태는 입력을 받기 시작함
    {
        controls.Player.Enable();
    }

    // Update is called once per frame
    void FixedUpdate() 
    {
        Vector2 dir = moveInput; // 플레이어가 움직이는 방향을 벡터로 저장
        
        dir = dir.normalized;

        rd.velocity = dir * speed;
    }


    //인풋매니져의 콜백함수
    private void onMove(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
        anim.SetBool("isMoving",true);
    }
    private void onMoveCanceled(InputAction.CallbackContext ctx)
    {
        moveInput = Vector2.zero;
        anim.SetBool("isMoving",false);
    }

    void TryShoot()
    {
        if (!canShoot) return;

        weapon.Shoot();
        StartCoroutine(FireCoolTime());
    }
    
    private System.Collections.IEnumerator FireCoolTime()
    {
        canShoot = false;
        yield return new WaitForSeconds(fireInterval);
        canShoot = true;
    }
    // 총 발사 함수
        private void onFire(InputAction.CallbackContext ctx)
    {
        TryShoot();
    }
    
}
