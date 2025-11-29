using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using Unity.Collections;

public class UpgradeUIButtonBinder : MonoBehaviour
{
    [Header("Mode Settings")]
    [Tooltip("체크하면 상점 모드 (중복 구매 가능, 돈 체크), 끄면 레벨업 모드 (하나 고르면 끝)")]
    public bool isShopMode = false; // 🔥 핵심 변수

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
        public GameObject costGroup; 
        public TextMeshProUGUI costText; 
        
        [HideInInspector] public UpgradeDefinition assignedData; // 현재 슬롯에 할당된 데이터 기억용
    }

    public AudioSource buttonSource;
    public AudioClip shopButtonSound;
    public AudioClip upgradeButtonSound;

    void OnEnable()
    {
        SetupRandomUpgrades();
    }

    public void SetupRandomUpgrades()
    {
        if (allUpgradePool.Count < uiSlots.Count) return;
        
        var validPool = allUpgradePool.Where(data => 
        {
            if (data.stat != UpgradeStat.BuildCost) return true;

            float currentCost = UpgradeManager.Instance.GetCurrentBuildCost(data.target);

            return currentCost >= 30; 
        }).ToList();

        var selectedUpgrades = validPool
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
        slot.assignedData = data; // 🔥 데이터 저장 (나중에 Refresh 할 때 씀)

        // 1. 아이콘 설정
        Sprite icon = GetSpriteForTarget(data.target);
        if (icon != null)
        {
            slot.targetIconImage.sprite = icon;
            slot.targetIconImage.enabled = true;
        }
        else slot.targetIconImage.enabled = false;

        // 2. 텍스트 설정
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

        // 3. 가격 UI 설정
        if (data.shopCost > 0)
        {
            if (slot.costGroup != null)
            {
                slot.costGroup.SetActive(true);
                slot.costText.text = $"{data.shopCost} $";
            }
        }
        else
        {
            if (slot.costGroup != null) slot.costGroup.SetActive(false);
        }

        // 4. 버튼 리스너 연결
        slot.button.onClick.RemoveAllListeners();
        // 🔥 수정됨: 클릭 시 데이터뿐만 아니라 '슬롯' 정보도 같이 넘김
        slot.button.onClick.AddListener(() => OnUpgradeSelected(slot, data));

        // 5. 초기 버튼 상태 설정 (돈 체크)
        UpdateSingleSlotState(slot); 
    }

    // 슬롯 하나의 상태(돈 부족 여부)를 갱신하는 함수
    void UpdateSingleSlotState(UpgradeSlot slot)
    {
        if (slot.assignedData == null) return;
        if (!slot.button.gameObject.activeSelf) return; // 이미 꺼진 버튼은 패스

        // 상점 모드이고 가격이 있을 때만 돈 체크
        if (isShopMode && slot.assignedData.shopCost > 0)
        {
            bool hasEnoughMoney = MoneyManager.Instance.hasMoney(slot.assignedData.shopCost);
            slot.button.interactable = hasEnoughMoney;

            if (slot.costText != null)
                slot.costText.color = hasEnoughMoney ? Color.white : Color.red;
        }
        else
        {
            // 상점 모드가 아니거나 무료면 항상 활성
            slot.button.interactable = true;
        }
    }

    // 🔥 핵심 수정: 슬롯(UI)과 데이터(Data)를 모두 받음
    void OnUpgradeSelected(UpgradeSlot clickedSlot, UpgradeDefinition data)
    {
        // [상점 모드 로직]
        if (isShopMode)
        {
            // 1. 돈 체크 및 차감
            if (data.shopCost > 0)
            {
                if (!MoneyManager.Instance.hasMoney(data.shopCost)) return;
                MoneyManager.Instance.SpendMoney(data.shopCost);
            }

            // 2. 업그레이드 적용
            UpgradeManager.Instance.ApplyUpgrade(data);

            buttonSource.PlayOneShot(shopButtonSound, 0.3f);

            // 3. 🔥 클릭한 버튼만 비활성화 (Sold Out 처리) -> 구매 완료된 느낌
            clickedSlot.button.interactable = false;
            // 필요하다면 버튼 자체를 숨기거나 "구매 완료" 텍스트로 바꿀 수도 있음
            // clickedSlot.button.gameObject.SetActive(false); 

            // 4. 🔥 남은 돈에 맞춰 다른 버튼들의 상태(색깔/활성여부) 갱신
            RefreshAllSlotsState();
        }
        // [일반 레벨업 로직]
        else
        {
            // 1. 업그레이드 적용
            UpgradeManager.Instance.ApplyUpgrade(data);

            buttonSource.PlayOneShot(upgradeButtonSound, 0.3f);

            // 2. 🔥 모든 버튼 비활성화 (하나만 고를 수 있음)
            foreach (var slot in uiSlots)
            {
                if (slot.button != null) slot.button.interactable = false;
            }

            Debug.Log("레벨업 보상 선택 완료. 패널을 닫습니다.");
             // Invoke("ClosePanel", 0.5f); // 필요 시 자동 닫기
        }
    }

    // 구매 후 모든 버튼의 상태(돈 부족 여부)를 다시 검사
    void RefreshAllSlotsState()
    {
        foreach (var slot in uiSlots)
        {
            // 이미 구매해서 비활성화된 버튼은 건드리지 않음
            if (slot.button.interactable == false) continue;

            UpdateSingleSlotState(slot);
        }
    }

    // ... (유틸리티 함수 생략: GetSpriteForTarget, GetTargetNameKR, GetStatNameKR) ...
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