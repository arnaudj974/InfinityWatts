using UnityEngine;

public class MoneyUpgrade : MonoBehaviour
{
    MoneySeller money;
    int lvlUpgrade;

    void Start()
    {
        money = FindFirstObjectByType<MoneySeller>();
    }

    [ContextMenu("Upgrade++")]
    public void UpgradeBonus()
    {
        Upgrade(lvlUpgrade + 1);
    }

    public void Upgrade(int i)
    {
        if (i > lvlUpgrade && i<8)
        {
            switch (i)
            {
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

    void Upgrade1()
    {
        money.SetVarNeg(0.3f);
        string s = "Réduction des pertes\r\nVariance basse (50% -> 30%)";
    }
    void Upgrade2()
    {
        money.SetPrixFix(1.1f);
        string s = "Meilleurs taux\r\n\r\nPrix de vente = 1.10€";
    }
    void Upgrade3()
    {
        money.SetPrixFix(1.2f);
        string s = "Négociation commerciale\r\n\r\nPrix de vente = 1.20€";
    }
    void Upgrade4()
    {
        money.SetPrixFix(1.3f);
        string s = "Contrats longue durée\r\n\r\nPrix de vente = 1.30€";
    }
    void Upgrade5()
    {
        money.SetVarPos(0.3f);
        string s = "Marché spéculatif\r\n\r\nVariance haute(10% -> 30%)";
    }
    void Upgrade6()
    {
        money.SetPrixFix(1.45f);
        string s = "Clients industriels\r\nPrix de vente = 1.45€";
    }
    void Upgrade7()
    {
        money.SetPrixFix(1.6f);
        string s = "Marché international\r\nPrix de vente = 1.60€";
    }

}
