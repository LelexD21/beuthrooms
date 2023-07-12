using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class OptionsMenu : MonoBehaviour
{

    public AudioMixer audiomixer;
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            backbutton();
        }
    }

    public void SetMasterVolume(float masterVolume)
    {
        AudioManager audioManager = FindObjectOfType<AudioManager>();
        if (audioManager != null)
        {
            audioManager.masterVolume = masterVolume;
        }
    }

    public void setMusicVolume(float musicVolume)
    {
        AudioManager audioManager = FindObjectOfType<AudioManager>();
        if (audioManager != null)
        {
            audioManager.musicVolume = musicVolume;
        }
    }

    public void setSFXVolume(float sfxVolume)
    {
        AudioManager audioManager = FindObjectOfType<AudioManager>();
        if (audioManager != null)
        {
            audioManager.sfxVolume = sfxVolume;
        }
    }

    public void backbutton()
    {
        SceneManager.LoadScene("Menu");
    }
}
