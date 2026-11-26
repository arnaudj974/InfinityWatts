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
        if (i > lvlUpgrade)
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
    }

    void Upgrade2()
    {
        attackZone.SetMultBonus(2);
        attackZone.SetPourcentageBonus(10);
    }

    void Upgrade3()
    {
        FindFirstObjectByType<ClickManager>().EnableHold();
    }

    void Upgrade4()
    {
        attackZone.SetDelaiPassif(2f);
    }

    void Upgrade5()
    {
        attackZone.SetMultBonus(3);
        attackZone.SetPourcentageBonus(20);
    }

    void Upgrade6()
    {
        attackZone.SetDelaiPassif(0.5f);
    }

    void Upgrade7()
    {
        attackZone.SetMultBonus(4);
        attackZone.SetPourcentageBonus(40);
    }
}
