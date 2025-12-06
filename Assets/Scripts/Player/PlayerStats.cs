using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    private float currentHP;
    [SerializeField] private int blankCount = 10;
    private bool isDamaged = false;
    public SpriteRenderer sr;
    public Animator anim;
    private int playerLayer;
    private int zombieLayer;
    private int footLayer;
    private int bodyLayer;
    private Rigidbody2D rd;
    private PlayerController controller;
    public Weapon weapon;
    


    void Awake()
    {   
        rd = GetComponent<Rigidbody2D>();
        controller = GetComponent<PlayerController>();
        playerLayer = LayerMask.NameToLayer("Player");
        zombieLayer = LayerMask.NameToLayer("Enemy"); 
        footLayer = LayerMask.NameToLayer("Foot");
        bodyLayer = LayerMask.NameToLayer("Body");
    }

    /***********************************************
                    체력 관련 함수들
    ***********************************************/
    public float GetHP() //HP 얼마있는지 반환
    {
        return currentHP;
    }

    public void TakeDamage(float damage)
    {
        if(isDamaged) {return;}

        Manager.HP.TakeDamage(damage);
        currentHP = Manager.HP.GetCurrentHP();

        if (currentHP <= 0)
        {
            Die();
            return;
        }
        StartCoroutine(invinciblity());
    }

    IEnumerator invinciblity() //무적시간 동안 깜빡임 코루틴
    { 
        isDamaged = true; 
        Physics2D.IgnoreLayerCollision(playerLayer, zombieLayer, true);
        Physics2D.IgnoreLayerCollision(playerLayer, bodyLayer, true);
        Physics2D.IgnoreLayerCollision(playerLayer, footLayer, true);
        int currentTime = 0; 
        while(currentTime < blankCount) // 설정된 시간 만큼 깜빡깜빡 + 피격x
        { 
            if(currentTime%2 == 0) sr.color = new Color32(255,255,255,90); else sr.color = new Color32(255,255,255,180); 
            yield return new WaitForSeconds(0.2f); currentTime++; 
        } 
        sr.color = new Color32(255,255,255,255); 
        Physics2D.IgnoreLayerCollision(playerLayer, zombieLayer, false);
        Physics2D.IgnoreLayerCollision(playerLayer, bodyLayer, false);
        Physics2D.IgnoreLayerCollision(playerLayer, footLayer, false);
        
        isDamaged = false; 
        yield return null; }

    public void Heal(float healingAmount)
    {
        Manager.HP.Heal(healingAmount);
        currentHP += healingAmount;
    }

    /***********************************************
                    사망 관련 함수
    ***********************************************/
    private void Die()
    {
        Debug.Log("게임 오버");
        controller.enabled = false;
        weapon.enabled = false;
        rd.bodyType = RigidbodyType2D.Static;
        anim.SetTrigger("die");
    }

}
