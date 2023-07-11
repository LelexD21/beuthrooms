using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource playerdetected;
    public AudioSource ambienteSound;
    public AudioSource footsteps;

    public AudioSource pickUp;
    public AudioSource drinking;
    public AudioSource eating;
    public AudioSource inventoryOpen;
    public AudioSource inventoryClose;
   
    public AudioSource dooropen;
    public AudioSource doorclosed;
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
        if (isChasing)
        {
            if(!playerdetected.isPlaying){
            Debug.Log("Chasing: " + playerdetected.isPlaying);
            ambienteSound.Stop();
            playerdetected.Play();
            }
        }
        else if(!isChasing)
        {
            Debug.Log("Not Chasing: " + playerdetected.isPlaying);
            if(!ambienteSound.isPlaying){
                playerdetected.Stop();
                ambienteSound.Play();
            }
        }
    }

     public void StartChasing()
    {
       isChasing = true;  
    }

    public void StopChasing()
    {
        isChasing = false;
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

    public void PlayEating()
    {
        eating.Play();
    }
    public void PlayDrinking()
    {
        drinking.Play();  
    }
    public void PlayPickUp()
    {
        pickUp.Play();
    }
    public void PlayInventoryClose()
    {
        inventoryClose.Play();
    }
      public void PlayInventoryOpen()
    {
        inventoryOpen.Play();
    }

    public void PlayDoorOpenSound(){
        dooropen.Play();
    }
    public void PlayDoorClosedSound(){
        doorclosed.Play();
    }
}
