using UnityEngine;

[CreateAssetMenu(menuName = "Upgrade/UpgradeDefinition")]
public class UpgradeDefinition : ScriptableObject
{
    public string upgradeName;
    public UpgradeType type;

    public float valueIncrease;   // 증가량
}
