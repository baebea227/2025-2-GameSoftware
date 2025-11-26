using UnityEngine;
using UnityEngine.UI;

public class ShopUIButtonBinder : MonoBehaviour
{
    public Button rifleTowerBtn;
    public Button flameTowerBtn;
    public Button barbedWireBtn;

    BuildManager buildManager;
    MoneyManager moneyManager;

    void Start()
    {
        rifleTowerBtn.onClick.AddListener(OnClickRifleTower); 
        flameTowerBtn.onClick.AddListener(OnClickFlameTower);
        barbedWireBtn.onClick.AddListener(OnClickBarbedWire);

        if(BuildManager.Instance != null && MoneyManager.Instance != null)
        {
            buildManager = BuildManager.Instance;
            moneyManager = MoneyManager.Instance;
        }

        if(buildManager.activeRifleTower)
            rifleTowerBtn.interactable = false;
        if(buildManager.activeFlameTower)
            flameTowerBtn.interactable = false;
        if(buildManager.activeBarbedWire)
            barbedWireBtn.interactable = false;
    }

    void OnClickRifleTower()
    {
        Debug.Log("[UIButtonBinder] Rifle Tower Button Clicked");

        if(moneyManager.hasMoney(100))
        {
            moneyManager.SpendMoney(100);
            buildManager.activeRifleTower = true;
            rifleTowerBtn.interactable = false;
        }
    }

    void OnClickFlameTower()
    {
        Debug.Log("[UIButtonBinder] Flame Tower Button Clicked");

        if(moneyManager.hasMoney(200))
        {
            moneyManager.SpendMoney(200);
            buildManager.activeFlameTower = true;
            flameTowerBtn.interactable = false;
        }
    }

    void OnClickBarbedWire()
    {
        Debug.Log("[UIButtonBinder] Barbed Wire Button Clicked");
        
        if(moneyManager.hasMoney(150))
        {
            moneyManager.SpendMoney(150);
            buildManager.activeBarbedWire = true;
            barbedWireBtn.interactable = false;
        }
    }
}
