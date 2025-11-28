using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class MoneyPanel : MonoBehaviour
{
    private TextMeshProUGUI moneyText;
    private int currentValue; // 현재 '목표' 금액
    private Coroutine animRoutine;

    private void Awake()
    {
        moneyText = GetComponentInChildren<TextMeshProUGUI>(true);  
    }

    private void Start()
    {
        // 🔥 [수정 1] 시작할 때는 애니메이션 없이 바로 값을 세팅하여
        // 0부터 카운팅되는 현상을 막습니다.
        if (MoneyManager.Instance != null)
        {
            currentValue = MoneyManager.Instance.Money;
            moneyText.text = $"{currentValue} $";
        }
    }

    private void OnEnable()
    {
        MoneyManager.OnMoneyChanged += UpdateMoneyText;
        BuildUIButtonBinder.OnBattleStart += HidePanel;
        FlowManager.OnBattleEnd += ShowPanel;
        FlowManager.OnMainSceneEnd += HidePanel;
        
        // 패널이 켜질 때 텍스트 갱신 (애니메이션 여부는 UpdateMoneyText에서 결정)
        UpdateMoneyText();
    }

    private void OnDisable()
    {
        // 이벤트 해제는 꼼꼼하게!
        if (MoneyManager.Instance != null) 
            MoneyManager.OnMoneyChanged -= UpdateMoneyText;
            
        BuildUIButtonBinder.OnBattleStart -= HidePanel;
        FlowManager.OnBattleEnd -= ShowPanel;
        FlowManager.OnMainSceneEnd -= HidePanel;
    }

    // ... HidePanel, ShowPanel, ShowAfterDelay 등은 기존 코드 유지 ...
    public void HidePanel()
    {
        StopAllCoroutines(); // 패널이 숨겨질 때 돌고 있던 애니메이션도 멈추는 게 안전함
        SetComponentsActive(false);
    }

    public void ShowPanel()
    {
        StartCoroutine(ShowAfterDelay());
    }

    private IEnumerator ShowAfterDelay()
    {
        yield return new WaitForSeconds(1f);
        SetComponentsActive(true);
        UpdateMoneyText();
    }
    
    // 컴포넌트 끄고 켜는 로직을 함수로 분리 (깔끔하게)
    private void SetComponentsActive(bool isActive)
    {
        foreach (var img in GetComponentsInChildren<Image>(true)) img.enabled = isActive;
        foreach (var txt in GetComponentsInChildren<TextMeshProUGUI>(true)) txt.enabled = isActive;
    }

    public void UpdateMoneyText()
    {
        // 텍스트가 비활성화 상태라면 굳이 계산하지 않음
        if (!moneyText.enabled) return;

        int newValue = MoneyManager.Instance.Money;

        // 값이 같으면 애니메이션 실행 안 함 (이미 잘 구현하심!)
        if (currentValue == newValue) 
        {
            moneyText.text = $"{newValue} $"; // 혹시 모르니 텍스트 확정
            return; 
        }

        if (animRoutine != null)
            StopCoroutine(animRoutine);

        // 🔥 [수정 2] 애니메이션 시작점을 'currentValue'가 아니라 
        // '현재 눈에 보이는 숫자'로 잡아야 애니메이션이 끊기지 않고 자연스럽게 이어짐
        int startValue = GetCurrentDisplayValue();

        animRoutine = StartCoroutine(AnimateMoney(startValue, newValue));

        currentValue = newValue; // 목표값 갱신
    }

    // 현재 텍스트에 적힌 숫자를 가져오는 헬퍼 함수
    private int GetCurrentDisplayValue()
    {
        // "100 $" 에서 숫자만 파싱
        string text = moneyText.text.Replace(" $", "").Trim();
        if (int.TryParse(text, out int result))
            return result;
        return currentValue; // 파싱 실패 시 그냥 현재 값 리턴
    }

    private IEnumerator AnimateMoney(int from, int to)
    {
        // 딜레이가 필요 없다면 제거해도 됨 (반응성을 위해 제거 추천)
        // yield return new WaitForSeconds(0.1f); 
        
        float time = 0f;
        float duration = 0.5f; // 시간 살짝 단축 (더 빠릿하게)

        while (time < duration)
        {
            time += Time.unscaledDeltaTime; // TimeScale이 0일 때도(일시정지 등) 돈은 올라가게 하려면 unscaled 사용
            float t = time / duration;
            
            // Lerp로 부드럽게 증가 (EaseOut 효과를 주려면 Mathf.SmoothStep 사용 가능)
            int val = (int)Mathf.Lerp(from, to, t);
            
            moneyText.text = $"{val} $";
            yield return null;
        }

        moneyText.text = $"{to} $"; // 최종 값 확정
    }
}