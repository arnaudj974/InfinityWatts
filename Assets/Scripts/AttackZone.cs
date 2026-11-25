using System.Collections;
using UnityEngine;

public class AttackZone : MonoBehaviour
{
    Elec elec;
    float delaiHold = 0.2f;
    bool isCoroutHoldStarted;
    Coroutine coroutHold;
    int elecBase = 1;
    int mult = 2;
    int pourcentageChanceBonus = 0;

    void Start()
    {
        elec = FindFirstObjectByType<Elec>();
    }

    public void SetDelaiHold(float f)
    {
        delaiHold = f;
    }

    int CalculValue()
    {
        return elecBase * Random.Range(0, 101) <= pourcentageChanceBonus ? mult : 1; 
    }
    public void OnClick()
    {
        elec.Add(CalculValue());
    }

    public void StartHoldClick()
    {
        coroutHold = StartCoroutine(HoldClick());
    }
    public void StopHoldClick()
    {
        if (isCoroutHoldStarted)
        {
            StopCoroutine(coroutHold);
            isCoroutHoldStarted = false;
        }
    }

    IEnumerator HoldClick()
    {
        isCoroutHoldStarted = true;
        while (true)
        {
            yield return new WaitForSeconds(delaiHold);
            OnClick();
        }
    }
}

