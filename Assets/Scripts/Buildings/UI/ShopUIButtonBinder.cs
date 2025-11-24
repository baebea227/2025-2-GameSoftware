using UnityEngine;
using UnityEngine.UI;

public class ShopUIButtonBinder : MonoBehaviour
{
    public Button rifleTowerBtn;
    public Button flameTowerBtn;
    public Button barbedWireBtn;

    void Start()
    {
        rifleTowerBtn.onClick.AddListener(OnClickRifleTower); 
        flameTowerBtn.onClick.AddListener(OnClickFlameTower);
        barbedWireBtn.onClick.AddListener(OnClickBarbedWire);
    }

    void OnClickRifleTower()
    {
        Debug.Log("[UIButtonBinder] Rifle Tower Button Clicked");

        var money = MoneyManager.Instance;
        if(money.hasMoney(100))
        {
            money.SpendMoney(100);
            BuildManager.Instance.activeRifleTower = true;
        }
    }

    void OnClickFlameTower()
    {
        Debug.Log("[UIButtonBinder] Flame Tower Button Clicked");

        var money = MoneyManager.Instance;
        if(money.hasMoney(200))
        {
            money.SpendMoney(200);
            BuildManager.Instance.activeFlameTower = true;
        }
    }

    void OnClickBarbedWire()
    {
        Debug.Log("[UIButtonBinder] Barbed Wire Button Clicked");
        
        var money = MoneyManager.Instance;
        if(money.hasMoney(150))
        {
            money.SpendMoney(150);
            BuildManager.Instance.activeBarbedWire = true;
        }
    }
}
