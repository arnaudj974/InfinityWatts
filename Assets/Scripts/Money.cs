using TMPro;
using UnityEngine;

public class Money : MonoBehaviour
{
    TextMeshProUGUI txt;
    int money = 0;
    void Start()
    {
        txt = GetComponent<TextMeshProUGUI>();
        txt.text = money.ToString();
    }

    public void AddShow(int mon)
    {
        money += mon;
        txt.text = money.ToString();
    }
}
