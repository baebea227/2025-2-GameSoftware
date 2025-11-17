using UnityEngine;

[CreateAssetMenu(fileName = "FlameTowerData", menuName = "Tower/FlameTowerData")]
public class FlameTowerData : BuildingData
{
    public int damage;
    public float fireRate;
    public float range;
    public float coneAngle;
}