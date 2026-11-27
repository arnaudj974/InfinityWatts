using UnityEngine;

public class ClickUpgrade : MonoBehaviour
{
    AttackZone attackZone;
    int lvlUpgrade;
    void Start()
    {
        attackZone = FindFirstObjectByType<AttackZone>();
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
        attackZone.SetDelaiPassif(5f);
        attackZone.StartClicPassif();
        string s = "Clic passif\r\n\r\nClic automatique toutes les 5 secondes";
    }

    void Upgrade2()
    {
        attackZone.SetMultBonus(2);
        attackZone.SetPourcentageBonus(10);
        string s = "Clic bonus\r\n\r\n10 % de chances de faire un clic critique x2";
    }

    void Upgrade3()
    {
        FindFirstObjectByType<ClickManager>().EnableHold();
        string s = "Clic en continu\r\n\r\nDébloque le maintien du doigt";
    }

    void Upgrade4()
    {
        attackZone.SetDelaiPassif(2f);
        string s = "Automatisation classique\r\n\r\n1 clic automatique toutes les 2 secondes";
    }

    void Upgrade5()
    {
        attackZone.SetMultBonus(3);
        attackZone.SetPourcentageBonus(20);
        string s = "Surcharge électrique\r\n\r\n20 % de chances de faire un clic critique x3";
    }

    void Upgrade6()
    {
        attackZone.SetDelaiPassif(0.5f);
        string s = "Automatisation avancée\r\n1 clic automatique toute les 0.5 seconde";
    }

    void Upgrade7()
    {
        attackZone.SetMultBonus(4);
        attackZone.SetPourcentageBonus(40);
        string s = "Surcharge nucléaire \r\n\r\n40 % de chances de faire un clique critique x4";
    }
}
