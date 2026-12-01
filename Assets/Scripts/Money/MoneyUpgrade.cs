using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MoneyUpgrade : MonoBehaviour
{
    MoneySeller moneySeller;
    Money money;
    Button button;
    string s_lvl = "MoneyUpgradeLvl";
    int lvlUpgrade = -1;
    int price = 0;
    TextMeshProUGUI text;

    void Awake()
    {
        moneySeller = FindFirstObjectByType<MoneySeller>();
        money = FindFirstObjectByType<Money>();
        button = GameObject.FindGameObjectWithTag("Buttonmoney").GetComponent<Button>();
        text = button.transform.GetComponentInChildren<TextMeshProUGUI>();
        UpgradeBonus(true);
    }

    void Update()
    {
        button.interactable = (money.GetMoney() >= price && Generator.genLvl > lvlUpgrade) ? true : false;
    }

    [ContextMenu("Upgrade++")]
    public void UpgradeBonus(bool free)
    {
        if (free || money.Buy(price)) Upgrade(lvlUpgrade + 1);
    }

    public void Upgrade(int i)
    {
        if (i > lvlUpgrade && i<8)
        {
            switch (i)
            {
                case 0: Upgrade0(); break;
                case 1: Upgrade1(); break;
                case 2: Upgrade2(); break;
                case 3: Upgrade3(); break;
                case 4: Upgrade4(); break;
                case 5: Upgrade5(); break;
                case 6: Upgrade6(); break;
                case 7: Upgrade7(); break;
            }
            lvlUpgrade = i;
        }
    }

    void Upgrade0()
    {
        button.onClick.AddListener(()=>UpgradeBonus(false));
        price = 190;
        text.text = "Réduction des pertes\r\nVariance basse (50% -> 30%)\r\n"+ price.ToString("N0", new CultureInfo("fr-FR")) + " €";
    }

    void Upgrade1()
    {
        moneySeller.SetVarNeg(0.3f);
        price = 770;
        text.text = "Meilleurs taux\r\nPrix de vente = 1.10€\r\n" + price.ToString("N0", new CultureInfo("fr-FR")) + " €";
    }
    void Upgrade2()
    {
        moneySeller.SetPrixFix(1.1f);
        price = 7100;
        text.text= "Négociation commerciale\r\nPrix de vente = 1.20€\r\n" + price.ToString("N0", new CultureInfo("fr-FR")) + " €";
    }
    void Upgrade3()
    {
        moneySeller.SetPrixFix(1.2f);
        price = 43000;
        text.text= "Contrats longue durée\r\nPrix de vente = 1.30€\r\n"+ price.ToString("N0", new CultureInfo("fr-FR")) + " €";
    }
    void Upgrade4()
    {
        moneySeller.SetPrixFix(1.3f);
        price = 320000;
        text.text= "Marché spéculatif\r\nVariance haute(10% -> 30%)\r\n" + price.ToString("N0", new CultureInfo("fr-FR")) + " €";
    }
    void Upgrade5()
    {
        moneySeller.SetVarPos(0.3f);
        price = 3200000;
        text.text= "Clients industriels\r\nPrix de vente = 1.45€\r\n"+ price.ToString("N0", new CultureInfo("fr-FR")) + " €";
    }
    void Upgrade6()
    {
        moneySeller.SetPrixFix(1.45f);
        price = 25000000;
        text.text= "Marché international\r\nPrix de vente = 1.60€\r\n"+ price.ToString("N0", new CultureInfo("fr-FR")) + " €";
    }
    void Upgrade7()
    {
        moneySeller.SetPrixFix(1.6f);
        text.text = "Toutes les upgrades de cente sont débloquées !";
        button.interactable = false;
    }

    void Save()
    {
        SaveManager.Instance.SetValue(s_lvl, lvlUpgrade);
    }

    void Load()
    {
        while (lvlUpgrade < SaveManager.Instance.GetValue(s_lvl))
        {
            UpgradeBonus(true);
        }
    }

    void OnEnable()
    {
        SaveManager.OnLoad += Load;
        SaveManager.OnSave += Save;
    }

    void OnDisable()
    {
        SaveManager.OnLoad -= Load;
        SaveManager.OnSave -= Save;
    }
}
