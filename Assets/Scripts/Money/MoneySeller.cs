using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MoneySeller : MonoBehaviour
{
    Money moneyPlayer;
    Elec elecPlayer;
    TextMeshProUGUI txt;
    Button but;
    float prixVenteFix = 1f;
    float prixVenteTmp;
    float varPos = 0.3f; //pourcentage
    float varNeg = 0.3f; //pourcentage
    float timeMAJ = 1f;

    void Start()
    {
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
            txt.text = $" 1 Watt = {prixVenteTmp} €";
            txt.color = prixVenteTmp < prixVenteFix ? Color.red : Color.green;
            yield return new WaitForSeconds(timeMAJ);
        }
    }

    void Sell()
    {
        moneyPlayer.AddShow((int)(elecPlayer.GetElec() * prixVenteTmp));
        elecPlayer.ResetElec();
    }

    public void SetPrixFix(int i)
    {
        prixVenteFix = i;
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
