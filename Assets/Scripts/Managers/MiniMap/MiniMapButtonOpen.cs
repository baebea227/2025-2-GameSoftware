using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiniMapButtonOpen : MonoBehaviour
{
    [SerializeField]
    private GameObject button;

    void Start()
    {
       Manager.Flow.OnBattleEnded += OpenButton;
    }

    private void OpenButton()
    {
        if (button != null)
        {
            button.SetActive(true);
        }
    }

}
