using UnityEngine;


public class FlowButtonHandler : MonoBehaviour
{
    public void OnSpawnButton()
    {
        Manager.Flow.SpawnEnemies();
    }
}
