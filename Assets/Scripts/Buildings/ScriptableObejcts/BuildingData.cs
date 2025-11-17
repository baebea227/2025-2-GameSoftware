using UnityEngine;

public abstract class BuildingData : ScriptableObject
{
    public string buildingName;
    public int buildCost;
    
    public Vector2 pivotOffset;
}
