using DG.Tweening;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource impactAS;
    public AudioSource explodeAS;
    public AudioSource positiveAS;
    public AudioSource failAS;
    public AudioSource coinCollectAS;

    public List<AudioSource> musicASs;

    public void PlayImpactAS()
    {
        impactAS.Play();
    }
    public void PlayExplodeAS()
    {
        explodeAS.Play();
    }
    public void PlayPositiveAS()
    {
        positiveAS.Play();
    }
    public void PlayFailAS()
    {
        failAS.Play();
    }
    public void PlayCoinCollectAS()
    {
        coinCollectAS.Play();
    }

    public void StartMusic(int levelNo)
    {
        foreach (var m in musicASs)
        {
            m.Stop();
            m.volume = .5f;
        }
        musicASs[(levelNo - 1) % musicASs.Count].Play();
    }

    public void StopMusic()
    {
        foreach (var m in musicASs)
        {
            m.DOFade(0,1f);
        }
    }
}
