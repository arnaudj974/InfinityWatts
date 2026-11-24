using System.Collections;
using UnityEngine;

public class AttackZone : MonoBehaviour
{
    Elec elec;
    float delaiHold = 0.2f;
    bool isCoroutStarted;
    Coroutine coroutHold;

    void Start()
    {
        elec = FindFirstObjectByType<Elec>();
    }

    public void SetDelaiHold(float f)
    {
        delaiHold = f;
    }

    public void OnClick()
    {
        elec.AddShow();
    }

    public void StartHoldClick()
    {
        coroutHold = StartCoroutine(HoldClick());
    }
    public void StopHoldClick()
    {
        if (isCoroutStarted)
        {
            StopCoroutine(coroutHold);
            isCoroutStarted = false;
        }
    }

    IEnumerator HoldClick()
    {
        isCoroutStarted = true;
        while (true)
        {
            yield return new WaitForSeconds(delaiHold);
            OnClick();
        }
    }
}

