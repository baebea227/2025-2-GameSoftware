using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HPTEST : MonoBehaviour
{
    float maxHP = 100f;
    float currentHP = 100f;

    // 클래스 전역에서 접근 가능한 필드로 선언
    HPBarInstance bar;

    private void Start()
    {
        // Start 안에서는 대입만
        bar = HPBar.makeHPBar(this, maxHP, currentHP, offset: new Vector3(0, 1f, 0));
    }

    public void deal()
    {
        currentHP -= 10f;
        Debug.Log(currentHP);
        bar?.updateHPBar(currentHP); // 클래스 필드 bar를 사용
    }

    public void remove()
    {
        bar?.removeHPBar();
    }
}
