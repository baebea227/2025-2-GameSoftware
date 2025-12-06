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
        // 보스 스테이지 보상창 비활성화
        if(Manager.Flow.GetCurrentLevel() == 5)  {
            Manager.Flow.GotoNextNode();
            Manager.Flow.CheckResult();
            yield break;
        }
        if (resultRoot != null)
        {
            // 보상 재화 적용
            int resultMoney = 100 + Manager.Flow.GetCurrentLevel() * 30;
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
