// 20223085 배상혁

using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class MoneyPanel : MonoBehaviour
{
    private TextMeshProUGUI moneyText;
    private int currentValue;
    private Coroutine animRoutine;

    private void Awake()
    {
        moneyText = GetComponentInChildren<TextMeshProUGUI>(true);  
    }

    private void Start()
    {
        // 시작할 때는 애니메이션 없이 바로 값을 세팅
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
        
        UpdateMoneyText();
    }

    private void OnDisable()
    {
        if (MoneyManager.Instance != null) 
            MoneyManager.OnMoneyChanged -= UpdateMoneyText;
            
        BuildUIButtonBinder.OnBattleStart -= HidePanel;
        FlowManager.OnBattleEnd -= ShowPanel;
        FlowManager.OnMainSceneEnd -= HidePanel;
    }

    public void HidePanel()
    {
        StopAllCoroutines();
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

        // 값이 같으면 애니메이션 실행 안 함
        if (currentValue == newValue) 
        {
            moneyText.text = $"{newValue} $";
            return; 
        }

        if (animRoutine != null)
            StopCoroutine(animRoutine);

        int startValue = GetCurrentDisplayValue();

        animRoutine = StartCoroutine(AnimateMoney(startValue, newValue));

        currentValue = newValue;
    }

    private int GetCurrentDisplayValue()
    {
        // "100 $" 에서 숫자만 파싱
        string text = moneyText.text.Replace(" $", "").Trim();
        if (int.TryParse(text, out int result))
            return result;
        return currentValue;
    }

    private IEnumerator AnimateMoney(int from, int to)
    {
        float time = 0f;
        float duration = 0.5f;

        while (time < duration)
        {
            time += Time.unscaledDeltaTime;
            float t = time / duration;
            
            // Lerp로 부드럽게 증가
            int val = (int)Mathf.Lerp(from, to, t);
            
            moneyText.text = $"{val} $";
            yield return null;
        }

        moneyText.text = $"{to} $";
    }
}