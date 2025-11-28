using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.UIElements.Experimental;

public class MoneyPanel : MonoBehaviour
{
    private TextMeshProUGUI moneyText;
    private int currentValue;
    private Coroutine animRoutine;

    private void Awake()
    {
        moneyText = GetComponentInChildren<TextMeshProUGUI>(true);  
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
        MoneyManager.OnMoneyChanged -= UpdateMoneyText;
        BuildUIButtonBinder.OnBattleStart -= HidePanel;
        FlowManager.OnBattleEnd -= ShowPanel;
        FlowManager.OnMainSceneEnd -= HidePanel;
    }

    public void HidePanel()
    {
        foreach (var img in GetComponentsInChildren<Image>(true))
            img.enabled = false;

        foreach (var txt in GetComponentsInChildren<TextMeshProUGUI>(true))
            txt.enabled = false;
    }

    public void ShowPanel()
    {
        StartCoroutine(ShowAfterDelay());
    }

    private IEnumerator ShowAfterDelay()
    {
        yield return new WaitForSeconds(1f);

        foreach (var img in GetComponentsInChildren<Image>(true))
            img.enabled = true;

        foreach (var txt in GetComponentsInChildren<TextMeshProUGUI>(true))
            txt.enabled = true;

        UpdateMoneyText();
    }

    public void UpdateMoneyText()
    {
        if (!moneyText.enabled)
            return;

        int newValue = MoneyManager.Instance.Money;

        if (animRoutine != null)
            StopCoroutine(animRoutine);

        animRoutine = StartCoroutine(AnimateMoney(currentValue, newValue));

        currentValue = newValue;
    }

    private IEnumerator AnimateMoney(int from, int to)
    {
        yield return new WaitForSeconds(0.3f);
        float time = 0f;
        float duration = 0.8f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;
            int val = (int)Mathf.Lerp(from, to, t);
            moneyText.text = val.ToString() + " $";
            yield return null;
        }

        moneyText.text = to.ToString() + " $";
    }
}
