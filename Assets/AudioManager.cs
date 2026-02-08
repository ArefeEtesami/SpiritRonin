using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioSource musicSource;
    public AudioSource sfxSource;

    public AudioClip enemySliceSFX;
    public AudioClip goodSpiritSFX;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        musicSource.Play();
    }

    public void PlayEnemySlice()
    {
        sfxSource.PlayOneShot(enemySliceSFX);
    }

    public void PlayGoodSpirit()
    {
        sfxSource.PlayOneShot(goodSpiritSFX);
    }
}