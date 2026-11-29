using System.Collections;
using UnityEngine;

public class AttackZone : MonoBehaviour
{
    Video video;
    Elec elec;
    float delaiHold = 0.2f;
    bool isCoroutHoldStarted;
    Coroutine coroutHold;
    int multBonus = 2;
    int pourcentageChanceBonus = 0;
    float delaiPassif;
    bool isCoroutClickPassifStarted;
    Coroutine coroutPassif;

    void Start()
    {
        elec = FindFirstObjectByType<Elec>();
        video = GetComponent<Video>();
    }

    void OnClick()
    {
        int value = Random.Range(1, 101) <= pourcentageChanceBonus ? multBonus : 1;
        elec.Add(value); 
    }

    public void SimpleClick()
    {
        video.PlaySec(false);
        OnClick();
    }

    public void StartHoldClick()
    {
        if(!isCoroutHoldStarted) coroutHold = StartCoroutine(HoldClick());
        video.Play();
    }
    public void StopHoldClick()
    {
        if (isCoroutHoldStarted)
        {
            video.Pause();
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

