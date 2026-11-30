using UnityEngine;
using UnityEngine.Audio;

public class AudioS : MonoBehaviour
{
    AudioSource audioS;

    void Start()
    {
        audioS = GetComponent<AudioSource>();
    }

    public void Play(bool court)
    {
        if (!audioS.isPlaying)
        {
            audioS.resource = Resources.Load<AudioResource>("Sound/" + (court ? "ElectricCourt" : "electricity-long"));
            if (!court) audioS.loop = true;
            audioS.Play();
        }
    }

    public void Stop()
    {
        if (audioS.isPlaying)
        {
            audioS.Stop();
            audioS.loop = false;
        }
    }

    
}
