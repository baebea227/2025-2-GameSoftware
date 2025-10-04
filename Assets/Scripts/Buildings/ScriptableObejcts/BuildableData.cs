using UnityEngine;

public abstract class BuildableData : ScriptableObject
{
    [Header("공통 속성")]
    public int id;
    public string buildableName;
    public int maxHp = 100;
    public int buildCost = 50;
}
