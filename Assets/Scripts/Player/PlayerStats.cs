using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{

    [Header("Base Stats")]
    [SerializeField] private int maxHP = 100;   // 최대 체력
    [SerializeField] private int currentHP;     // 현재 체력
    [SerializeField] private int gold = 0;      // 보유 골드

    void Awake()
    {   
        // 처음 체력은 풀피로 시작
        currentHP = maxHP;
    }

    /***********************************************
                    체력 관련 함수들
    ***********************************************/
    public int GetHP() //HP 얼마있는지 반환
    {
        return currentHP;
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        Debug.Log(string.Format("HP가 닳았습니다.\n 현재 HP: {0}", currentHP));
        if (currentHP <= 0)
        {
            currentHP = 0;
            Die();
        }
    }

    public void Heal(int heal)
    {
        currentHP = Mathf.Min(heal + currentHP, maxHP);
    }

    /***********************************************
                    재화 관련 함수들
    ***********************************************/
    public int GetGold() //gold 얼마있는지 반환
    {
        return gold;
    }

    public void AddGold(int amount) //돈획득(오버플로우 확인 안함 필요시 추가)
    {
        gold += amount;
    }

    public bool SpendGold(int amount) // 돈사용 (돈이 부족할 경우 false  반환)
    {
        if (gold < amount)
        {
            return false;
        }
        else
        {
            gold -= amount;
            return true;
        }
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
