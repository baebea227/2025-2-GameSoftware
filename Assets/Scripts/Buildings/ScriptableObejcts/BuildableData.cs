using UnityEngine;

public abstract class BuildableData : ScriptableObject
{
    public int id;
    public string buildableName;
    public int maxHp = 100;
    public int buildCost = 50;
}
