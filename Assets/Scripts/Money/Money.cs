using TMPro;
using UnityEngine;

public class Money : MonoBehaviour
{
    TextMeshProUGUI txt;
    int money = 0;
    void Start()
    {
        txt = GetComponent<TextMeshProUGUI>();
        Show();
    }

    public void AddShow(int mon)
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

    public void SetMoney(int mon)
    {
        money -= mon;
    }
}
