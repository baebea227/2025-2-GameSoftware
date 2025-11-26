using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoOpenMap : MonoBehaviour
{
    [SerializeField]
    private GameObject minimap;
    private void Start()
    {
        StartCoroutine(WaitAndOpen());
    }

    private IEnumerator WaitAndOpen()
    {
        yield return new WaitForSeconds(3f);
        if (minimap != null)
        {
            minimap.SetActive(true);
        }
        yield break;
    }
}
