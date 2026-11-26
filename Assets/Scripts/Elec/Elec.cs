using TMPro;
using UnityEngine;

public class Elec : MonoBehaviour
{
    ElecSlider elecSlider;
    TextMeshProUGUI txt;
    int elec = 0;
    int battery = 20;

    void Start()
    {
        elecSlider = FindAnyObjectByType<ElecSlider>();
        txt = GetComponent<TextMeshProUGUI>();
        txt.text = elec.ToString();
        SetBattery(battery);
    }

    public void Add(int value)
    {
        elec = Mathf.Clamp(elec + value, 0, battery);
        Show();
    }

    void Show()
    {
        txt.text = elec.ToString();
        elecSlider.SetValue(elec);
    }

    public int GetElec()
    {
        return elec;
    }

    public void ResetElec()
    {
        elec = 0;
        Show();
    }

    void SetBattery(int newBat)
    {
        battery = newBat;
        elecSlider.SetMaxValue(newBat);
    }
}
