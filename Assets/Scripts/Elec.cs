using TMPro;
using UnityEngine;

public class Elec : MonoBehaviour
{
    TextMeshProUGUI txt;
    int elec = 0;

    void Start()
    {
        txt = GetComponent<TextMeshProUGUI>();
        txt.text = elec.ToString();
    }

    public void AddShow()
    {
        elec++;
        txt.text = elec.ToString();
    }

    public int GetElec()
    {
        return elec;
    }
    public void ResetElec()
    {
        elec = 0;
        txt.text = elec.ToString();
    }
}
