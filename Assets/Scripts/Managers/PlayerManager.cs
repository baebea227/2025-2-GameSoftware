using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerManager
{
    private GameObject player;

    public PlayerManager()
    {
        SceneManager.sceneLoaded += FindPlayer;
        SceneManager.sceneLoaded += SetPlayerActiveFalse;
        BuildUIButtonBinder.OnBattleStart += SetPlayerActiveTrue;
        FlowManager.OnBattleEnd += SetPlayerActiveFalse;
    }

    private void FindPlayer(Scene scene, LoadSceneMode mode)
    {
        player = null;

        GameObject[] roots = scene.GetRootGameObjects();

        foreach (var root in roots)
        {
            if (root.CompareTag("Player"))
            {
                player = root;
                break;
            }
        }
    }

    private void SetPlayerActiveTrue()
    {
        SetPlayerActive(true);
    }

    private void SetPlayerActiveFalse()
    {
        SetPlayerActive(false);
    }

    private void SetPlayerActiveFalse(Scene s, LoadSceneMode l)
    {
        SetPlayerActive(false);
    }

    private void SetPlayerActive(bool active)
    {
        if (player != null)
        {
            player.SetActive(active);
        }
    }
}
