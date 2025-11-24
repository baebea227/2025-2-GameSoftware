using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHPBar : MonoBehaviour
{  
    private float percent = 1f;

    public void updateHP(float newPercent)
    {
        gameObject.GetComponent<Image>().fillAmount = newPercent;
        percent = newPercent;
        Debug.Log("HP bar percent:"+ percent);
    }
}
