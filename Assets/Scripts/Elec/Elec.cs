using TMPro;
using UnityEngine;

public class Elec : MonoBehaviour
{
    Video video;
    ElecSlider elecSlider;
    TextMeshProUGUI txt;
    int elecPlayer = 0;
    int battery = 100;
    int elecBase = 5;
    float multBase = 1;

    void Start()
    {
        video = FindFirstObjectByType<Video>();
        video.SetPlaySpeed(multBase);
        elecSlider = FindAnyObjectByType<ElecSlider>();
        elecSlider.SetMaxValue(battery);
        txt = GetComponent<TextMeshProUGUI>();
        txt.text = elecPlayer.ToString();
    }

    public void Add(int value)
    {
        int elecTemp = (int)(elecBase * multBase * value);
        elecPlayer = Mathf.Clamp(elecPlayer + elecTemp, 0, battery);
        if (battery <= elecPlayer) video.Pause();
        Show();
    }

    void Show()
    {
        txt.text = elecPlayer.ToString();
        elecSlider.SetValue(elecPlayer);
    }

    public int GetElec()
    {
        return elecPlayer;
    }

    public void ResetElec()
    {
        elecPlayer = 0;
        Show();
    }

    public void SetBattery(int mult)
    {
        battery *= mult;
        elecSlider.SetMaxValue(battery);
    }

    public void SetElecBase(int i)
    {
        elecBase = i;
    }
    public void SetMult(float f)
    {
        multBase = f;
        video.SetPlaySpeed(f);
    }
}
