using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenResultPage : MonoBehaviour
{
    [SerializeField]
    private GameObject resultRoot;
    private void Start()
    {
        if (resultRoot != null)
        {
            resultRoot.SetActive(false);
        }
        Debug.Log("START");
        Manager.Flow.OnBattleEnd -= Open;
        Manager.Flow.OnBattleEnd += Open;
    }

    private void Open()
    {
        Debug.Log("OPEN");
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

    private void OnDestroy()
    {
        Manager.Flow.OnBattleEnd -= Open;
    }
}
