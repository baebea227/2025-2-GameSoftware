// 20223085 배상혁

using UnityEngine;
using UnityEngine.InputSystem.Interactions;

[System.Serializable]
public class TowerRuntimeStats
{
    public float damage;
    public float fireRate;
    public float range;
    public int buildCost;
    public float slowFactor;

    public void CopyFrom(RifleTowerData data)
    {
        damage = data.damage;
        fireRate = data.fireRate;
        range = data.range;
        buildCost = data.buildCost;
    }

    public void CopyFrom(FlameTowerData data)
    {
        damage = data.damage;
        fireRate = data.fireRate;
        range = data.range;
        buildCost = data.buildCost;
    }
    
    public void CopyFrom(BarbedWireData data)
    {
        slowFactor = data.slowFactor;
        buildCost = data.buildCost;
    }
}

public class UpgradeManager : MonoBehaviour {
    
    public static UpgradeManager Instance;
    
    public RifleTowerData rifleTowerSource;
    public FlameTowerData flameTowerSource;
    public BarbedWireData barbedWireSource;

    public TowerRuntimeStats currentRifleStats;
    public TowerRuntimeStats currentFlameStats;
    public TowerRuntimeStats currentBarbedWireStats;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeAllStats();
        }
        else Destroy(gameObject);
    }

    void OnEnable()
    {
        FlowManager.OnStartNewGame += InitializeAllStats;
    }

    void OnDisable()
    {
        FlowManager.OnStartNewGame -= InitializeAllStats;
    }

    public void InitializeAllStats()
    {
        currentRifleStats = new TowerRuntimeStats();
        currentFlameStats = new TowerRuntimeStats();
        currentBarbedWireStats = new TowerRuntimeStats();

        currentRifleStats.CopyFrom(rifleTowerSource);
        currentFlameStats.CopyFrom(flameTowerSource);
        currentBarbedWireStats.CopyFrom(barbedWireSource);

        Debug.Log("[UpgradeManager] 모든 스탯이 초기값으로 리셋되었습니다.");
    }

    public void ApplyUpgrade(UpgradeDefinition data)
    {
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

        string typeStr = (data.type == UpgradeCalculationType.Multiplier) ? "배" : "추가";
        Debug.Log($"[UpgradeManager] {data.target} >> {data.stat} 강화 완료! ({data.valueIncrease} {typeStr})");
    }

    // 1. 라이플 타워 적용
    private void ApplyToRifleTower(UpgradeDefinition data)
    {
        switch (data.stat)
        {
            case UpgradeStat.Damage:
                if (data.type == UpgradeCalculationType.Multiplier)
                    currentRifleStats.damage = currentRifleStats.damage * data.valueIncrease;
                else
                    currentRifleStats.damage += data.valueIncrease;
                break;

            case UpgradeStat.AttackSpeed:
                if (data.type == UpgradeCalculationType.Multiplier)
                    currentRifleStats.fireRate *= data.valueIncrease;
                else
                    currentRifleStats.fireRate += data.valueIncrease;
                break;

            case UpgradeStat.Range:
                if (data.type == UpgradeCalculationType.Multiplier)
                    currentRifleStats.range *= data.valueIncrease;
                else
                    currentRifleStats.range += data.valueIncrease;
                break;

            case UpgradeStat.BuildCost:
                if (data.type == UpgradeCalculationType.Multiplier)
                {
                    // 예: 0.9배가 되면 10% 할인
                    currentRifleStats.buildCost = (int)(currentRifleStats.buildCost * data.valueIncrease);
                }
                else
                {
                    // 예: 10만큼 '감소' (Additive는 비용에서 뺌)
                    currentRifleStats.buildCost = Mathf.Max(0, currentRifleStats.buildCost - (int)data.valueIncrease);
                }
                break;
        }
    }

    // 2. 화염 타워 적용
    private void ApplyToFlameTower(UpgradeDefinition data)
    {
        switch (data.stat)
        {
            case UpgradeStat.Damage:
                if (data.type == UpgradeCalculationType.Multiplier)
                    currentFlameStats.damage = (int)(currentFlameStats.damage * data.valueIncrease);
                else
                    currentFlameStats.damage += (int)data.valueIncrease;
                break;

            case UpgradeStat.AttackSpeed:
                if (data.type == UpgradeCalculationType.Multiplier)
                    currentFlameStats.fireRate *= data.valueIncrease;
                else
                    currentFlameStats.fireRate += data.valueIncrease;
                break;

            case UpgradeStat.Range:
                if (data.type == UpgradeCalculationType.Multiplier)
                    currentFlameStats.range *= data.valueIncrease;
                else
                    currentFlameStats.range += data.valueIncrease;
                break;

            case UpgradeStat.BuildCost:
                if (data.type == UpgradeCalculationType.Multiplier)
                {
                    currentFlameStats.buildCost = (int)(currentFlameStats.buildCost * data.valueIncrease);
                }
                else
                {
                    currentFlameStats.buildCost = Mathf.Max(0, currentFlameStats.buildCost - (int)data.valueIncrease);
                }
                break;
        }
    }

    // 3. 철조망 적용
    private void ApplyToBarbedWire(UpgradeDefinition data)
    {
        switch (data.stat)
        {
            case UpgradeStat.BuildCost:
                if (data.type == UpgradeCalculationType.Multiplier)
                {
                    currentBarbedWireStats.buildCost = (int)(currentBarbedWireStats.buildCost * data.valueIncrease);
                }
                else
                {
                    currentBarbedWireStats.buildCost = Mathf.Max(0, currentBarbedWireStats.buildCost - (int)data.valueIncrease);
                }
                break;

            default:
                Debug.LogWarning($"[UpgradeManager] 철조망에는 {data.stat} 스탯이 없습니다.");
                break;
        }
    }

    public int GetCurrentBuildCost(UpgradeTarget target)
    {
        switch (target)
        {
            case UpgradeTarget.RifleTower:
                return currentRifleStats.buildCost;
            case UpgradeTarget.FlameTower:
                return currentFlameStats.buildCost;
            case UpgradeTarget.BarbedWire:
                return currentBarbedWireStats.buildCost;
            default:
                return 0;
        }
    }
}