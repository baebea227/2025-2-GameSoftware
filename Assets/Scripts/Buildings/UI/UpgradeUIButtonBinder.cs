using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeUIButtonBinder : MonoBehaviour
{
    // 버튼과 텍스트, 데이터를 묶어서 관리하기 위한 클래스
    [System.Serializable]
    public class UpgradeSlot
    {
        public Button button;
        public TextMeshProUGUI label;
        public UpgradeDefinition data; // 인스펙터에서 미리 할당하거나, 코드로 주입 가능
    }

    // 인스펙터에서 3개의 버튼 슬롯을 등록하세요
    public List<UpgradeSlot> slots;

    void Start()
    {
        // 시작 시 각 버튼에 이벤트 연결
        foreach (var slot in slots)
        {
            InitializeSlot(slot);
        }
    }

    void InitializeSlot(UpgradeSlot slot)
    {
        if (slot.data == null) return;

        // 1. 스탯 종류에 따라 꼬리표(suffix)와 기호(sign) 결정
        string suffix = "";

        switch (slot.data.stat)
        {
            case UpgradeStat.Damage:
            case UpgradeStat.AttackSpeed:
            case UpgradeStat.Range:
                suffix = "배 증가";
                break;

            case UpgradeStat.BuildCost:
                suffix = "감소";
                break;
        }
        // 2. 텍스트 적용
        // 예시 출력: "Damage (+5 증가)", "AttackSpeed (x1.1배 증가)", "BuildCost (-10 감소)"
        slot.label.text = $"{slot.data.stat}\n{slot.data.valueIncrease} {suffix}";
        
        // 버튼 초기화
        slot.button.interactable = true;
        slot.button.onClick.RemoveAllListeners(); // 기존 리스너 제거 (중복 방지)
        
        // 클릭 이벤트 연결 (람다식 사용)
        slot.button.onClick.AddListener(() => OnClick(slot.data));
    }

    void OnClick(UpgradeDefinition selectedData)
    {
        // 1. 업그레이드 적용
        UpgradeManager.Instance.ApplyUpgrade(selectedData);

        // 2. 모든 버튼 비활성화 (중복 선택 방지)
        foreach (var slot in slots)
        {
            slot.button.interactable = false;
        }
    }
}