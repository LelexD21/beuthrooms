using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StepController : MonoBehaviour
{
   //public AudioClip schrittSound;
    public AudioSource schrittSound;
    private bool isMoving;
    // Start is called before the first frame update
    void Start()
    {
        schrittSound = GetComponent<AudioSource>();
        //audioSource.clip = schrittSound;
    }

    // Update is called once per frame
    void Update()
    {
    if (isMoving && !schrittSound.isPlaying)
    {
        schrittSound.Play();
    }
    }
}
