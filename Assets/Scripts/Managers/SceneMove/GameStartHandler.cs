using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameStartHandler : MonoBehaviour
{
    private void Awake()
    {
        Manager.Instance.Call();
    }
    public void StartGame()
    {
        Manager.Flow.StartNewGame();
        Manager.Scene.LoadSceneForNode(NodeType.Start);
    }
}
