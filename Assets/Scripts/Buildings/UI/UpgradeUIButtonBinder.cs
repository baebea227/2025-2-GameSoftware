using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Linq; 

public class UpgradeUIButtonBinder : MonoBehaviour
{
    [Header("Panel Reference")]
    public GameObject upgradePanel; 

    [Header("Data Source")]
    public List<UpgradeDefinition> allUpgradePool;

    [Header("UI Icons")]
    public List<TargetIconData> iconDatabase;

    [Header("UI Slots")]
    public List<UpgradeSlot> uiSlots;

    [System.Serializable]
    public class TargetIconData
    {
        public UpgradeTarget target;
        public Sprite icon;
    }

    [System.Serializable]
    public class UpgradeSlot
    {
        public Button button;
        public Image targetIconImage;
        public TextMeshProUGUI infoText;
        
        // 🔥 [추가] 가격 표시용 UI 그룹 (비용이 0일 때 통째로 끄기 위함)
        // 이 오브젝트 자식으로 '코인 이미지'와 '가격 텍스트'를 넣어두세요.
        public GameObject costGroup; 
        public TextMeshProUGUI costText; 
    }

    void OnEnable()
    {
        SetupRandomUpgrades();
    }

    public void SetupRandomUpgrades()
    {
        if (allUpgradePool.Count < uiSlots.Count) return;

        var selectedUpgrades = allUpgradePool
                                .OrderBy(x => System.Guid.NewGuid())
                                .Take(uiSlots.Count)
                                .ToList();

        for (int i = 0; i < uiSlots.Count; i++)
        {
            UpdateSlotUI(uiSlots[i], selectedUpgrades[i]);
        }
    }

    void UpdateSlotUI(UpgradeSlot slot, UpgradeDefinition data)
    {
        // 1. 아이콘 설정 (기존 동일)
        Sprite icon = GetSpriteForTarget(data.target);
        if (icon != null)
        {
            slot.targetIconImage.sprite = icon;
            slot.targetIconImage.enabled = true;
        }
        else slot.targetIconImage.enabled = false;

        // 2. 텍스트 설정 (기존 동일)
        string statName = GetStatNameKR(data.stat);
        string targetName = GetTargetNameKR(data.target);
        string valueStr = "";
        string suffix = "";

        if (data.type == UpgradeCalculationType.Multiplier)
        {
            valueStr = $"x {data.valueIncrease}";
            suffix = "배"; 
        }
        else 
        {
            if (data.stat == UpgradeStat.BuildCost) valueStr = $"-{data.valueIncrease}";
            else valueStr = $"+{data.valueIncrease}";
        }

        if (data.stat == UpgradeStat.BuildCost) suffix += " 감소";
        else suffix += " 증가";

        slot.infoText.text = $"[{targetName}]\n{statName}\n<size=150%>{valueStr}</size> {suffix}";

        // ------------------------------------------------------------------
        // 🔥 [핵심 수정] 상점 비용 처리 로직
        // ------------------------------------------------------------------
        
        bool isAffordable = true; // 살 수 있는가?

        // 비용이 0보다 크면 상점 모드
        if (data.shopCost > 0)
        {
            if (slot.costGroup != null)
            {
                slot.costGroup.SetActive(true); // 코인+가격 UI 켜기
                slot.costText.text = $"{data.shopCost} $"; // 가격 표시
            }

            // 돈이 부족하면 버튼 비활성화 (MoneyManager가 있다고 가정)
            if (MoneyManager.Instance.hasMoney(data.shopCost) == false)
            {
                isAffordable = false;
                // (선택) 돈 없을 때 텍스트 빨간색으로?
                //if (slot.costText != null) slot.costText.color = Color.red; 
            }
            else
            {
                // if (slot.costText != null) slot.costText.color = Color.white;
            }
        }
        else
        {
            // 비용이 0이면 무료(레벨업 보상) -> 가격 UI 끄기
            if (slot.costGroup != null)
            {
                slot.costGroup.SetActive(false);
            }
        }

        // 3. 버튼 리스너 연결
        slot.button.onClick.RemoveAllListeners();
        
        if (isAffordable)
        {
            slot.button.interactable = true;
            slot.button.onClick.AddListener(() => OnUpgradeSelected(data));
        }
        else
        {
            slot.button.interactable = false; // 돈 없으면 클릭 불가
        }
    }

    void OnUpgradeSelected(UpgradeDefinition selectedData)
    {
        // 🔥 [추가] 상점이라면 돈 차감
        if (selectedData.shopCost > 0)
        {
            // 더블 체크 (UI 갱신 텀 사이에 돈을 썼을 수도 있으니)
            if (!MoneyManager.Instance.hasMoney(selectedData.shopCost)) return;

            MoneyManager.Instance.SpendMoney(selectedData.shopCost);
            Debug.Log($"[Shop] {selectedData.shopCost}원 지불 완료");
        }

        // 1. 매니저에게 적용 요청
        UpgradeManager.Instance.ApplyUpgrade(selectedData);

        Debug.Log($"선택됨: {selectedData.target} - {selectedData.stat}");

        // 2. 버튼 비활성화 (중복 구매 방지)
        foreach (var slot in uiSlots)
        {
            if (slot.button != null) slot.button.interactable = false;
        }
        
        // (상점이라면 구매 후에도 패널을 닫지 않고, 
        //  새로운 상품을 보여주거나 닫기 버튼을 따로 누르게 할 수도 있음.
        //  여기서는 일단 선택 시 비활성화 로직 유지)
    }

    // (유틸리티 함수들은 기존과 동일하므로 생략)
    private Sprite GetSpriteForTarget(UpgradeTarget target) 
    { 
        var data = iconDatabase.Find(x => x.target == target);
        return data != null ? data.icon : null;
    }
    private string GetTargetNameKR(UpgradeTarget target)
    {
        switch (target)
        {
            case UpgradeTarget.RifleTower: return "라이플타워";
            case UpgradeTarget.FlameTower: return "화염방사기";
            case UpgradeTarget.BarbedWire: return "철조망";
            default: return target.ToString();
        }
    }

    // 스탯 Enum을 한글로 변환
    private string GetStatNameKR(UpgradeStat stat)
    {
        switch (stat)
        {
            case UpgradeStat.Damage: return "공격력";
            case UpgradeStat.AttackSpeed: return "공격 속도";
            case UpgradeStat.Range: return "사거리";
            case UpgradeStat.BuildCost: return "건설 비용";
            default: return stat.ToString();
        }
    }
}