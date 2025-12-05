// 20223085 배상혁

using UnityEngine;

[CreateAssetMenu(fileName = "FlameTowerData", menuName = "Tower/FlameTowerData")]
public class FlameTowerData : BuildingData
{
    public float damage;
    public float fireRate;
    public float range;
}