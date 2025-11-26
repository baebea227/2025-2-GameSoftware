using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HPManager
{
    private static float HPStat = 100f;
    private float maxHP = HPStat;
    private float currentHP = HPStat;
    private float percent = 1f;
    private bool isAlive = true;

    public static Action OnPlayerDie;

    public HPManager() {
        FlowManager.OnStartNewGame += StartAgain;
    }

    public void StartAgain()
    {
        maxHP = HPStat;
        currentHP = HPStat;
        isAlive = true;
    }

    public float GetMaxHP()
    { 
        return maxHP;
    }
    public float GetCurrentHP()
    {
        return currentHP;
    }

    public float GetPercentage()
    {
        return percent;
    }

    public void TakeDamage(float damage)
    {
        if (isAlive)
        {
            currentHP -= damage;
            percent = currentHP / maxHP;
            if (currentHP <= 0)
            {
                currentHP = 0;
                isAlive = false;
                OnPlayerDie?.Invoke();
                GameOver();
            }
        }
    }

    private void GameOver()
    {
        Manager.Instance.StartCoroutine(WaitAndGameOver());
    }

    private IEnumerator WaitAndGameOver()
    {
        yield return new WaitForSeconds(3f);
        Manager.Scene.LoadGameOverScene();
        yield break;
    }

    public void Heal(float healingAmount)
    {
        currentHP += healingAmount;
        percent = currentHP / maxHP;
        if (currentHP > maxHP)
        {
            currentHP = maxHP;
        }
    }

    public void MaxHPChange(float newMaxHP)
    {
        float percent = currentHP / maxHP;
        maxHP = newMaxHP;
        currentHP = percent * maxHP;
    }
}
