using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenResultPage : MonoBehaviour
{
    [SerializeField]
    private GameObject resultRoot;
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
            resultRoot.SetActive(true);
        }
        yield break;
    }

    private void OnDisable()
    {
        FlowManager.OnBattleEnd -= Open;
    }
}
