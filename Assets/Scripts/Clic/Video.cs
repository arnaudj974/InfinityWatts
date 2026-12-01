using System.Collections;
using UnityEngine;
using UnityEngine.Video;

public class Video : MonoBehaviour
{
    VideoPlayer[] video = new VideoPlayer[7];
    SpriteRenderer[] sprite = new SpriteRenderer[7];
    Coroutine coroutPlay;
    bool isCoroutPlayStarted;
    float timePlay=0.1f;
    int ind = 0;
    string s_ind="VideoIndex";

    void Awake()
    {
      /*  for(int i = 0; i < 7; i++)
        {
            ind = i;
            
            video[i] = transform.GetChild(i).GetComponent<VideoPlayer>();
            sprite[i] = transform.GetChild(i).GetComponent<SpriteRenderer>();
            SetVideo();
        }
        ind = 0;
        SetOrder();*/
    }

    IEnumerator Start()
    {
        for (int i = 0; i < 7; i++)
        {
            ind = i;

            video[i] = transform.GetChild(i).GetComponent<VideoPlayer>();
            sprite[i] = transform.GetChild(i).GetComponent<SpriteRenderer>();
            SetVideo();
            yield return null;
        }
        ind = 0;
        SetOrder();
    }

    public void SetPlaySpeed(float f)
    {
        SetSpeed(f);
    }

    IEnumerator SetSpeed(float f)
    {
        yield return new WaitForSeconds(0.1f);
        video[ind].playbackSpeed = f;
    }

    public void Play()
    {
        video[ind].Play();
    }

    public void Pause()
    {
        video[ind].Pause();
    }

    public void PlaySec(bool nul)
    {
        if (isCoroutPlayStarted) StopCoroutine(coroutPlay);
        coroutPlay = StartCoroutine(PlayPause(nul));
    }

    IEnumerator PlayPause(bool nul)
    {
        isCoroutPlayStarted = true;
        Play();
        if (nul) yield return null;
        else yield return new WaitForSeconds(timePlay);
        Pause();
        isCoroutPlayStarted = false;
    }

    void SetVideo()
    {
        string fileName;
        fileName = ind switch
        {
            1 => "electrogen",
            2 => "panneauSolaire",
            3 => "eolienne",
            4 => "barrage",
            5 => "biofuel",
            6 => "nuclear",
            0 or _ => "velo"
        };
        video[ind].clip = Resources.Load<VideoClip>("Video/" + fileName);
        PlaySec(true);
    }

    public void SetIndex(int i)
    {
        ind = i;
        SetOrder();
    }

    public void SetOrder()
    {
        for (int i = 0; i < 7; i++)
        {
            if (i != ind) sprite[i].sortingOrder = 0;
            else sprite[i].sortingOrder = 1;
        }
    }

    IEnumerator SetOrderCoroutine()
    {
        yield return new WaitForSeconds(0.1f);
        for (int i = 0; i < 7; i++)
        {
            if (i != ind) sprite[i].sortingOrder = 0;
            else sprite[i].sortingOrder = 1;
        }
    }

    void Load()
    {
        ind = SaveManager.Instance.GetValue(s_ind);
        StartCoroutine(SetOrderCoroutine());
    }

    void Save()
    {
        SaveManager.Instance.SetValue(s_ind, ind);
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
