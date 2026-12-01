using System.Collections;
using System.Globalization;
using TMPro;
using UnityEngine;

public class Money : MonoBehaviour
{
    TextMeshProUGUI txt;
    int money = 0;
    string s_money = "MoneyPlayer";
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
        txt.text = money.ToString("N0", new CultureInfo("fr-FR"));
    }

    IEnumerator ShowC()
    {
        yield return new WaitForSeconds(0.1f);
        txt.text = money.ToString("N0", new CultureInfo("fr-FR"));
    }
    public int GetMoney()
    {
        return money;
    }

    public bool Buy(int mon)
    {
        if (mon > money) return false;

        money -= mon;
        StartCoroutine(ShowC());
        return true;
    }

    void Save()
    {
        SaveManager.Instance.SetValue(s_money, money);
    }

    void Load()
    {
        money = SaveManager.Instance.GetValue(s_money);
        StartCoroutine(ShowC());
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
