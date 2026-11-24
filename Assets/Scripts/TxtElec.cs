using TMPro;
using UnityEngine;

public class TxtElec : MonoBehaviour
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
}
