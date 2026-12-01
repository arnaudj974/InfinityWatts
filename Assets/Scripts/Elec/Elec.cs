using System.Globalization;
using TMPro;
using UnityEngine;

public class Elec : MonoBehaviour
{
    AudioS audioS;
    Video video;
    ElecSlider elecSlider;
    TextMeshProUGUI txt;
    int elecPlayer = 0;
    int battery = 1000000;
    int elecBase = 50000;
    float multBase = 1;
    string s_elecPlayer = "elecPlayer";
    string s_battery = "elecBattery";
    string s_elecBase = "elecBase";
    string s_multBase = "elecMultBase";

    void Awake()
    {
        audioS = FindFirstObjectByType<AudioS>();
        video = FindFirstObjectByType<Video>();
        elecSlider = FindAnyObjectByType<ElecSlider>();
        txt = GetComponent<TextMeshProUGUI>();
    }
    void Start()
    {
        elecSlider.SetMaxValue(battery);
        txt.text = elecPlayer.ToString();
    }

    public void Add(int value)
    {
        int elecTemp = (int)(elecBase * multBase * value);
        elecPlayer = Mathf.Clamp(elecPlayer + elecTemp, 0, battery);
        if (battery <= elecPlayer)
        {
            video.Pause();
            audioS.Stop();
        }
        Show();
    }

    void Show()
    {
        txt.text = elecPlayer.ToString("N0", new CultureInfo("fr-FR"));
        elecSlider.SetValue(elecPlayer);
        elecSlider.SetMaxValue(battery);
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

    void Save()
    {
        SaveManager.Instance.SetValue(s_elecBase, elecBase);
        SaveManager.Instance.SetValue(s_elecPlayer, elecPlayer);
        SaveManager.Instance.SetValue(s_battery, battery);
        SaveManager.Instance.SetValue(s_multBase, multBase);
    }

    void Load()
    {
        elecBase=SaveManager.Instance.GetValue(s_elecBase);
        elecPlayer=SaveManager.Instance.GetValue(s_elecPlayer);
        battery=SaveManager.Instance.GetValue(s_battery);
        multBase=SaveManager.Instance.GetValue(s_multBase, true);
        video.SetPlaySpeed(multBase);
        Show();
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
