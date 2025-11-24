using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance;

    public RifleTowerData rifleTowerData;
    public FlameTowerData flameTowerData;
    public BarbedWireData barbedWireData;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    public void ApplyUpgrade(UpgradeDefinition data)
    {
        switch (data.type)
        {
            case UpgradeType.PlayerDamage:
                Debug.Log($"[UpgradeManager] 플레이어 데미지 {data.valueIncrease} 만큼 증가");
                break;

            case UpgradeType.PlayerAttackSpeed:
                Debug.Log($"[UpgradeManager] 플레이어 공격 속도 {data.valueIncrease} 만큼 증가");
                break;

            case UpgradeType.PlayerMoveSpeed:
                Debug.Log($"[UpgradeManager] 플레이어 이동 속도 {data.valueIncrease} 만큼 증가");
                break;

            case UpgradeType.TowerDamage:
                rifleTowerData.damage += (int)data.valueIncrease;
                break;

            case UpgradeType.TowerRange:
                rifleTowerData.range += data.valueIncrease;
                break;

            case UpgradeType.TowerAttackSpeed:
                rifleTowerData.fireRate += data.valueIncrease;
                break;
        }
    }
}
