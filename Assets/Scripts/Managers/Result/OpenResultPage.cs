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
        Manager.Flow.OnBattleEnd += Open;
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
        Manager.Flow.OnBattleEnd -= Open;
    }
}
