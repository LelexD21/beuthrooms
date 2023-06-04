using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource playerdetected;
    public AudioSource ambienteSound;

    public AudioSource footsteps;
    private bool isChasing;
    private bool isMoving;
    private bool isSneaking;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

       if (isChasing && !playerdetected.isPlaying)
        {
           ambienteSound.Play(); 
        } 
    }

     public void PlayChasingSound()
    {
        isChasing = true;
        if (!playerdetected.isPlaying)
        {
            ambienteSound.Stop();
            playerdetected.Play();
        } 
    }

    public void StopChasingSound()
    {
        isChasing = false;
        playerdetected.Stop();
        ambienteSound.Play();
    }

    public void PlayFootstepSound()
    {
        isMoving = true;
        if(!footsteps.isPlaying){
            footsteps.Play();
            footsteps.pitch = 1.0f;
        }
    
    }
    public void StopFootstepSound()
    {
        isMoving = false;
        if (footsteps.isPlaying)
        {
            footsteps.Stop();
            
        }
    }
    public void PlayFootstepSoundFaster()
    {
        PlayFootstepSound();
        footsteps.pitch = 1.5f;
    }
}
