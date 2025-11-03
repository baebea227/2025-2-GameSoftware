using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{

    [Header("Base Stats")]
    [SerializeField] private float maxHP = 100f;   // 최대 체력
    [SerializeField] private float currentHP;     // 현재 체력

    void Awake()
    {   
        // 처음 체력은 풀피로 시작
        currentHP = maxHP;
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
        currentHP -= damage;
        Debug.Log(string.Format("HP가 닳았습니다.\n 현재 HP: {0}", currentHP));
        if (currentHP <= 0)
        {
            currentHP = 0;
            Die();
        }
    }

    public void Heal(float heal)
    {
        currentHP = Mathf.Min(heal + currentHP, maxHP);
    }

    /***********************************************
                    사망 관련 함수
    ***********************************************/
    private void Die()
    {
        Debug.Log("게임 오버");
        // 게임 restart 나 메인화면으로 같은 UI 와 연동한 기능들 추가 하면 될듯
    }

}
