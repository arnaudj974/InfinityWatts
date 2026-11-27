using TMPro;
using UnityEngine;

public class Money : MonoBehaviour
{
    TextMeshProUGUI txt;
    int money = 0;
    void Awake()
    {
        txt = GetComponent<TextMeshProUGUI>();
        Show();
    }

    public void Sell(int mon)
    {
        money += mon;
        Show();
    }

    void Show()
    {
        txt.text = money.ToString();
    }

    public int GetMoney()
    {
        return money;
    }

    public bool Buy(int mon)
    {
        if (mon > money) return false;

        money -= mon;
        Show();
        return true;
    }
}
