using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class OpenResultPage : MonoBehaviour
{
    [SerializeField]
    private GameObject resultRoot;
    public TextMeshProUGUI resultMoneyText;
    private void OnEnable()
    {
        if (resultRoot != null)
        {
            resultRoot.SetActive(false);
        }
        FlowManager.OnBattleEnd += Open;
    }

    private void Open()
    {
        StartCoroutine(WaitAndOpen());
    }

    private IEnumerator WaitAndOpen()
    {
        yield return new WaitForSeconds(1f);
        if (resultRoot != null)
        {
            int resultMoney = 50 + Manager.Flow.GetCurrentLevel() * 50;
            if(resultMoneyText != null) resultMoneyText.text = resultMoney + " $";
            resultRoot.SetActive(true);
            MoneyManager.Instance.AddMoney(resultMoney);
        }
        yield break;
    }

    private void OnDisable()
    {
        FlowManager.OnBattleEnd -= Open;
    }
}
