using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MoneySeller : MonoBehaviour
{
    AudioSource audioS;
    Money moneyPlayer;
    Elec elecPlayer;
    TextMeshProUGUI txt;
    Button but;
    float prixVenteFix = 1f;
    float prixVenteTmp;
    float varPos = 0.1f; //pourcentage
    float varNeg = 0.5f; //pourcentage
    float timeMAJ = 1f;

    void Start()
    {
        audioS = GetComponent<AudioSource>();
        txt = transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        moneyPlayer = FindFirstObjectByType<Money>();
        elecPlayer = FindFirstObjectByType<Elec>();
        StartCoroutine(ChangePrix());
    }

    void OnEnable()
    {
        but = GetComponent<Button>();
        but.onClick.AddListener(Sell);
    }
    private void OnDisable()
    {
        but.onClick.RemoveListener(Sell);
    }

    IEnumerator ChangePrix()
    {
        while (true)
        {
            prixVenteTmp = System.MathF.Round(Random.Range(prixVenteFix - varNeg*prixVenteFix, prixVenteFix + varPos*prixVenteFix),2);
            txt.text = $"sell (1 watt = {prixVenteTmp} €)";
            txt.color = prixVenteTmp < prixVenteFix ? Color.red : Color.green;
            yield return new WaitForSeconds(timeMAJ);
        }
    }

    void Sell()
    {
        if (elecPlayer.GetElec() > 0)
        {
            moneyPlayer.Sell((int)(elecPlayer.GetElec() * prixVenteTmp));
            elecPlayer.ResetElec();
            audioS.Play();
        }
    }

    public void SetPrixFix(float f)
    {
        prixVenteFix = f;
    }

    public void SetVarPos(float f)
    {
        varPos = f;
    }

    public void SetVarNeg(float f)
    {
        varNeg = f;
    }

}
