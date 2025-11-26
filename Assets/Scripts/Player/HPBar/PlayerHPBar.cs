using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHPBar : MonoBehaviour
{  
    private float percent = 1f;
    public void Start()
    {
        percent = Manager.HP.GetPercentage();
    }

    public void Update()
    {
        percent = Manager.HP.GetPercentage();
        gameObject.GetComponent<Image>().fillAmount = percent;
    }
}
