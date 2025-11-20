using UnityEngine;

public class FlowManager
{
    private int Level = 1;

    public void SpawnEnemies(SpawnData data)
    {
        if (data == null)
        {
            Debug.LogWarning("FlowManager: SpawnData is null.");
            return;
        }

        Manager.Spawn.SpawnStart(data);
    }
}
