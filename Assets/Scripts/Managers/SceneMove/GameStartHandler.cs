using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameStartHandler : MonoBehaviour
{
    public void StartGame()
    {
        Manager.MapGenerate.StartNewRun();
        Manager.HP.StartAgain();
        Manager.Scene.LoadSceneForNode(NodeType.Start);
    }
}
