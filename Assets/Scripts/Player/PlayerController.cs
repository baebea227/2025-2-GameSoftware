using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Move")]
    [SerializeField] private float speed = 5f;

    private float minX = -8.5f;
    private float maxX = 8.5f;

    [Header("Player model Option")]
    private PlayerControls controls;
    public Weapon weapon;
    private Vector2 moveInput;
    private Rigidbody2D rd;
    public Animator anim;
    public Animator weaponAnim;
    private bool isFire = false;
    private Coroutine fireRoutine;


    void Awake()
    {
        rd = GetComponent<Rigidbody2D>();
        controls = new PlayerControls();
        controls.Player.Move.performed += onMove;
        controls.Player.Move.canceled += onMoveCanceled;
        controls.Player.Fire.performed += onFirePerformed;
        controls.Player.Fire.canceled += onFireCanceled;
    }

    private void OnDisable()
    {
        controls.Player.Disable();
    }

    private void OnEnable()
    {
        controls.Player.Enable();
    }

    void FixedUpdate()
    {
        Vector2 dir = moveInput;
        dir = dir.normalized;
        rd.velocity = dir * speed;

        Vector2 pos = rd.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        rd.position = pos;
    }

    private void onMove(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
        anim.SetBool("isMoving", true);
    }

    private void onMoveCanceled(InputAction.CallbackContext ctx)
    {
        moveInput = Vector2.zero;
        anim.SetBool("isMoving", false);
    }

    private void onFirePerformed(InputAction.CallbackContext ctx)
    {
        isFire = true;
        if (fireRoutine == null)
            fireRoutine = StartCoroutine(FireLoop());
    }

    private void onFireCanceled(InputAction.CallbackContext ctx)
    {
        isFire = false;
    }

    private IEnumerator FireLoop()
    {
        while (isFire)
        {
            weapon.TryShoot();
            yield return null;
        }

        fireRoutine = null;
    }
}
