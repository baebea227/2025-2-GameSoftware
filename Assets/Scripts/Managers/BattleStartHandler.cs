using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleStartHandler : MonoBehaviour
{
    public void StartBattle()
    {
        Manager.Flow.SpawnEnemies();
    }
}
