using System.Collections;
using UnityEngine;
using UnityEngine.Video;

public class Video : MonoBehaviour
{
    VideoPlayer video;
    Coroutine coroutPlay;
    bool isCoroutPlayStarted;
    float timePlay=0.1f;

    void Start()
    {
        video = GetComponent<VideoPlayer>();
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

    public void PlaySec()
    {
        if (isCoroutPlayStarted) StopCoroutine(coroutPlay);
        coroutPlay = StartCoroutine(PlayPause());
    }

    IEnumerator PlayPause()
    {
        isCoroutPlayStarted = true;
        Play();
        yield return new WaitForSeconds(timePlay);
        Pause();
        isCoroutPlayStarted = false;
    }

}
