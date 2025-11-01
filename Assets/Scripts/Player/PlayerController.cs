using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Scripting.APIUpdating;

public class PlayerController : MonoBehaviour
{
    // 플레이어 스펙관련 툴
    [Header("Move")]
    [SerializeField] private float speed = 5f; //플레이어 이동속도
    [SerializeField] private bool normalizeDiagonal = true; // 대각선으로 이동할때 속도가 루트 2배 되는걸 방지

    [Header("Player model Option")]
    [SerializeField] private Transform model;

    private PlayerControls controls;
    public Weapon weapon;
    private Vector2 moveInput;
    private Rigidbody2D rd;
    private float lastAngle;

    void Awake()
    {
        rd = GetComponent<Rigidbody2D>();
        controls = new PlayerControls(); //안풋시스템 객체 생성
        controls.Player.Move.performed += onMove;
        controls.Player.Move.canceled += onMoveCanceled;
        // 마우스 입력 받아서 fire 호출
        controls.Player.Fire.performed += onFire;
    }

    void Start()
    {
        lastAngle = transform.eulerAngles.z;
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
    void FixedUpdate() //플레이이의 움직임은 fixed로 업데이트
    {
        Vector2 dir = moveInput;

        
        if (moveInput != Vector2.zero)
        {
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            lastAngle = angle;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0, 0, lastAngle);
        }
        
        if (normalizeDiagonal && dir.sqrMagnitude > 1f) // 대각선 이동시 속도 유지
        {
            dir = dir.normalized;
        }

        
        rd.velocity = dir * speed;
    }


    //인풋매니져의 콜백함수
    private void onMove(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
    }
    private void onMoveCanceled(InputAction.CallbackContext ctx)
    {
        moveInput = Vector2.zero;
    }
    
        private void onFire(InputAction.CallbackContext ctx)
    {
        Vector3 mousepos = Mouse.current.position.ReadValue();
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousepos);
        worldPos.z = 0f;
        Vector2 worldPos2D = worldPos;
        weapon.Shoot(worldPos2D);
    }
    
}
