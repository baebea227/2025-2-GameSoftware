using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance;

    [Header("Data References")]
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
        // 타겟(타워/장애물 종류)에 따라 전용 처리 함수로 분기
        switch (data.target)
        {
            case UpgradeTarget.RifleTower:
                ApplyToRifleTower(data);
                break;

            case UpgradeTarget.FlameTower:
                ApplyToFlameTower(data);
                break;

            case UpgradeTarget.BarbedWire:
                ApplyToBarbedWire(data);
                break;
        }

        Debug.Log($"[UpgradeManager] {data.target} >> {data.stat} 강화 완료! ({data.valueIncrease})");
    }

    // 1. 라이플 타워 전용 처리
    private void ApplyToRifleTower(UpgradeDefinition data)
    {
        switch (data.stat)
        {
            case UpgradeStat.Damage:
                rifleTowerData.damage *= (int)data.valueIncrease;
                break;
            case UpgradeStat.AttackSpeed:
                rifleTowerData.fireRate *= data.valueIncrease;
                break;
            case UpgradeStat.Range:
                rifleTowerData.range *= data.valueIncrease;
                break;
            case UpgradeStat.BuildCost:
                rifleTowerData.buildCost = Mathf.Max(0, rifleTowerData.buildCost - (int)data.valueIncrease);
                break;
        }
    }

    // 2. 화염 타워 전용 처리
    private void ApplyToFlameTower(UpgradeDefinition data)
    {
        switch (data.stat)
        {
            case UpgradeStat.Damage:
                flameTowerData.damage *= (int)data.valueIncrease;
                break;
            case UpgradeStat.AttackSpeed:
                flameTowerData.fireRate *= data.valueIncrease;
                break;
            case UpgradeStat.Range:
                flameTowerData.range *= data.valueIncrease;
                break;
            case UpgradeStat.BuildCost:
                flameTowerData.buildCost = Mathf.Max(0, flameTowerData.buildCost - (int)data.valueIncrease);
                break;
        }
    }

    // 3. 철조망 전용 처리
    private void ApplyToBarbedWire(UpgradeDefinition data)
    {
        switch (data.stat)
        {
            case UpgradeStat.BuildCost:
                barbedWireData.buildCost = Mathf.Max(0, barbedWireData.buildCost - (int)data.valueIncrease);
                break;
            
            // 철조망은 사거리나 공속 개념이 없으므로 해당 케이스 생략 (또는 경고 로그)
            default:
                Debug.LogWarning($"[UpgradeManager] 철조망에는 {data.stat} 스탯이 없습니다.");
                break;
        }
    }
}