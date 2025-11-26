using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoOpenMap : MonoBehaviour
{
    [SerializeField]
    private GameObject minimap;

    private void OnEnable()
    {
        Train.OnTrainArrived += OpenMap;
    }

    private void OnDisable()
    {
        Train.OnTrainArrived -= OpenMap;
    }

    private void OpenMap()
    {
        if (minimap != null)
        {
            minimap.SetActive(true);
        }
    }
}
