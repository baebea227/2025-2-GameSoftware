using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResultButtonHandler : MonoBehaviour
{
    public void OnClicked()
    {
        Manager.Flow.GotoNextNode();
        Manager.Flow.CheckResult();
    }
}
