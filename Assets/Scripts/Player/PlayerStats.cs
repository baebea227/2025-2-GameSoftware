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
    private PlayerController controller;
    public Weapon weapon;
    private PlayerHPBar hpBar;


    void Awake()
    {   
        if (hpBar == null)
        {
            hpBar = FindObjectOfType<PlayerHPBar>(true); // 비활성 포함해서 검색
            if (hpBar == null)
            {
                Debug.LogError("[PlayerStats] PlayerHPBar를 씬에서 찾지 못했습니다.");
            }
        
        }
        controller = GetComponent<PlayerController>();
        playerLayer = LayerMask.NameToLayer("Player");
        zombieLayer = LayerMask.NameToLayer("Enemy"); 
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
        Debug.Log(Manager.HP.GetPercentage());
        hpBar.updateHP(Manager.HP.GetPercentage());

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
        Physics2D.IgnoreLayerCollision(playerLayer, zombieLayer, true);// 두 레이어의 피격을 비활성화

        int currentTime = 0;
        while(currentTime < blankCount) // 설정된 시간 만큼 깜빡깜빡 + 피격x
        {
            if(currentTime%2 == 0)
                sr.color = new Color32(255,255,255,90);
            
            else
                sr.color = new Color32(255,255,255,180);

            yield return new WaitForSeconds(0.2f);
            currentTime++;
        }
        sr.color = new Color32(255,255,255,255);
        Physics2D.IgnoreLayerCollision(playerLayer, zombieLayer, false); // 두 레이어의 피격을 활성화
        isDamaged = false;

        yield return null;
    }

    public void Heal(float healingAmount)
    {
        Manager.HP.Heal(healingAmount);
        currentHP += healingAmount;
        hpBar.updateHP(Manager.HP.GetPercentage());
    }

    /***********************************************
                    사망 관련 함수
    ***********************************************/
    private void Die()
    {
        Debug.Log("게임 오버");
        controller.enabled = false;
        weapon.enabled = false;
        anim.SetTrigger("die");
    }

}
