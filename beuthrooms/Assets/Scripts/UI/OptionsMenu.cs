using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class OptionsMenu : MonoBehaviour
{

    public AudioMixer audiomixer;
    
    public void SetMasterVolume(float masterVolume)
    {
        audiomixer.SetFloat("masterVolume", masterVolume);
    }

    public void setMusicVolume(float musicVolume)
    {
        
    }

    public void setSFXVolume(float sfxVolume)
    {
        
    }
}
