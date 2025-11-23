using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HPManager
{
    private static float HPStat = 100f;
    private float maxHP = HPStat;
    private float currentHP = HPStat;

    public Action OnPlayerDie;

    public float GetMaxHP()
    { 
        return maxHP;
    }
    public float GetCurrentHP()
    {
        return currentHP;
    }

    public void TakeDamage(float damage)
    {
        currentHP -= damage;
        if (currentHP <= 0)
        {
            currentHP = 0;
            OnPlayerDie?.Invoke();
        }
    }

    public void Heal(float healingAmount)
    {
        currentHP += healingAmount;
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
