using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ClickUpgrade : MonoBehaviour
{
    Money money;
    AttackZone attackZone;
    Button button;
    string s_lvl = "ClickUpgradeLvl";
    int lvlUpgrade=-1;
    int price=0;
    TextMeshProUGUI text;
    void Awake()
    {
        money = FindFirstObjectByType<Money>();
        attackZone = FindFirstObjectByType<AttackZone>();
        button = GameObject.FindGameObjectWithTag("Buttonclic").GetComponent<Button>();
        text = button.transform.GetComponentInChildren<TextMeshProUGUI>();
        UpgradeBonus(true);
    }

    [ContextMenu("Upgrade++")]
    public void UpgradeBonus(bool free)
    {
        if (money.Buy(price) || free) Upgrade(lvlUpgrade + 1);
    }

    void Update()
    {
        button.interactable = (money.GetMoney() >= price && Generator.genLvl > lvlUpgrade) ? true : false;
    }

    public void Upgrade(int i)
    {
        if (i > lvlUpgrade && i < 8)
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
        button.onClick.AddListener(() => UpgradeBonus(false));
        price = 200;
        text.text = "Clic passif\r\nClic automatique toutes les 5 secondes\r\n"+price.ToString("N0", new CultureInfo("fr-FR"))+" €";  
    }

    void Upgrade1()
    {
        attackZone.SetDelaiPassif(5f);
        attackZone.StartClicPassif();
        price = 600;
        text.text = "Clic bonus\r\n10 % de chances de faire un clic critique x2\r\n" + price.ToString("N0", new CultureInfo("fr-FR")) + " €"; 
     }

    void Upgrade2()
    {
        attackZone.SetMultBonus(2);
        attackZone.SetPourcentageBonus(10);
        price = 12000;
        text.text = "Clic en continu\r\nDébloque le maintien du doigt\r\n" + price.ToString("N0", new CultureInfo("fr-FR")) + " €";
    }

    void Upgrade3()
    {
        FindFirstObjectByType<ClickManager>().EnableHold();
        price = 75000;
        text.text = "Automatisation classique\r\n1 clic automatique toutes les 2 secondes\r\n" + price.ToString("N0", new CultureInfo("fr-FR")) + " €";
    }

    void Upgrade4()
    {
        attackZone.SetDelaiPassif(2f);
        price = 480000;
        text.text= "Surcharge électrique\r\n20 % de chances de faire un clic critique x3\r\n" + price.ToString("N0", new CultureInfo("fr-FR")) + " €";
      }

    void Upgrade5()
    {
        attackZone.SetMultBonus(3);
        attackZone.SetPourcentageBonus(20);
        price = 8000000;
        text.text= "Automatisation avancée\r\n1 clic automatique toute les 0.5 seconde\r\n" + price.ToString("N0", new CultureInfo("fr-FR")) + " €";
    }

    void Upgrade6()
    {
        attackZone.SetDelaiPassif(0.5f);
        price = 50000000;
        text.text= "Surcharge nucléaire \r\n40 % de chances de faire un clique critique x4\r\n" + price.ToString("N0", new CultureInfo("fr-FR")) + " €";   
    }

    void Upgrade7()
    {
        attackZone.SetMultBonus(4);
        attackZone.SetPourcentageBonus(40);
        text.text = "Toutes les upgrades de clic sont débloquées !";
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
