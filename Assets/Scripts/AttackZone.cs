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
    float delaiPassif = 5f;

    void Start()
    {
        elec = FindFirstObjectByType<Elec>();
        //StartClicPassif();
    }

    public void OnClick()
    {
        int value= elecBase * Random.Range(0, 101) <= pourcentageChanceBonus ? mult : 1;
        elec.Add(value);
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
    public void SetDelaiHold(float f)
    {
        delaiHold = f;
    }

    public void StartClicPassif()
    {
        StartCoroutine(ClicPassif());
    }

    IEnumerator ClicPassif()
    {
        while (true)
        {
            yield return new WaitForSeconds(delaiPassif);
            OnClick();
        }
    }

    public void SetDelaiPassif(float f)
    {
        delaiPassif = f;
    }

    public void SetMult(int i)
    {
        mult = i;
    }

    public void SetPourcentage(int i)
    {
        pourcentageChanceBonus = i;
    }
}

