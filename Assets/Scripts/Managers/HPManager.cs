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

    public Action OnPlayerDie;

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
        currentHP -= damage;
        percent = currentHP / maxHP;
        if (currentHP <= 0)
        {
            currentHP = 0;
            OnPlayerDie?.Invoke();
        }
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
