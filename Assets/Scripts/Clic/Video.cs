using System.Collections;
using UnityEngine;
using UnityEngine.Video;

public class Video : MonoBehaviour
{
    VideoPlayer video;
    Coroutine coroutPlay;
    bool isCoroutPlayStarted;
    float timePlay=0.1f;
    int ind;
    string s_ind="VideoIndex";

    void Awake()
    {
        video = GetComponent<VideoPlayer>();
        SetVideo();
    }

    public void SetPlaySpeed(float f)
    {
        video.playbackSpeed = f;
    }

    public void Play()
    {
        video.Play();
    }

    public void Pause()
    {
        video.Pause();
    }

    public void PlaySec(bool nul)
    {
        if (coroutPlay != null) StopCoroutine(coroutPlay);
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
            2 => "electrogen",
            3 => "panneauSolaire",
            4 => "eolienne",
            5 => "barrage",
            6 => "biofuel",
            7 => "nuclear",
            1 or _ => "velo"
        };
        Debug.Log("Video SetVideo " + fileName);
        video.clip = Resources.Load<VideoClip>("Video/" + fileName);
        PlaySec(true);
    }

    public void SetIndex(int i)
    {
        ind = i;
        SetVideo();
        SaveManager.Instance.SetValue(s_ind, ind);
    }

    void Load()
    {
        ind = SaveManager.Instance.GetValue(s_ind);
        SetVideo();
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
