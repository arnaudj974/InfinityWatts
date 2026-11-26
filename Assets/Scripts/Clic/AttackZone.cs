using System.Collections;
using UnityEngine;

public class AttackZone : MonoBehaviour
{
    Elec elec;
    float delaiHold = 0.2f;
    bool isCoroutHoldStarted;
    Coroutine coroutHold;
    int elecBase = 1;
    int multBase = 1;
    int multBonus = 2;
    int pourcentageChanceBonus = 0;
    float delaiPassif = 3f;
    bool isCoroutClickPassifStarted;
    Coroutine coroutPassif;

    void Start()
    {
        elec = FindFirstObjectByType<Elec>();
        //StartClicPassif();
    }

    public void OnClick()
    {
        int value = elecBase * multBase * Random.Range(0, 101) <= pourcentageChanceBonus ? multBonus : 1;
        elec.Add(value);
    }

    public void StartHoldClick()
    {
        if(!isCoroutHoldStarted) coroutHold = StartCoroutine(HoldClick());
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
        if(!isCoroutClickPassifStarted) coroutPassif = StartCoroutine(ClicPassif());
    }

    IEnumerator ClicPassif()
    {
        isCoroutClickPassifStarted = true;
        while (true)
        {
            yield return new WaitForSeconds(delaiPassif);
            OnClick();
        }
    }

    public void SetElecBase(int i)
    {
        elecBase = i;
    }
    public void SetMult(int i)
    {
        multBase = i;
    }

    public void SetDelaiPassif(float f)
    {
        delaiPassif = f;
    }

    public void SetMultBonus(int i)
    {
        multBonus = i;
    }

    public void SetPourcentageBonus(int i)
    {
        pourcentageChanceBonus = i;
    }
}

