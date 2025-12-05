// 20223085 배상혁

// 업그레이드할 대상
public enum UpgradeTarget
{
    RifleTower,
    FlameTower,
    BarbedWire
}

// 강화할 스탯 종류
public enum UpgradeStat
{
    Damage,         // 타워/장애물 공격력
    Range,          // 사거리
    AttackSpeed,    // 공격 속도
    BuildCost       // 건설 비용 (감소)
}

public enum UpgradeCalculationType
{
    Multiplier, // 곱연산 (예: x1.5배)
    Additive    // 합연산 (예: +10)
}

[System.Serializable]
public class UpgradeDefinition
{
    public UpgradeTarget target;  // 대상: 라이플, 화염, 철조망
    public UpgradeStat stat;      // 종류: 데미지, 사거리, 공속, 비용
    public UpgradeCalculationType type; // 계산 방식: 곱연산, 합연산
    public float valueIncrease;   // 수치 (비용의 경우 감소량)

    public int shopCost = 0; // 상점에서의 업그레이드 비용
}