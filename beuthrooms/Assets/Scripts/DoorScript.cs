using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorScript : MonoBehaviour
{
    public int index =-1;
    public bool open = false;
    public float doorOpenAngle = 90f;
    public float doorCloseAngle = 0f;
    public float smooth = 2f;

    public AudioManager audioManager;

    // Start is called before the first frame update
    void Start()
    {
        audioManager = GetComponent<AudioManager>();
    }

    public void ChangeDoorState()
    {
        open = !open;
    }

    // Update is called once per frame
    void Update()
    {
        if(open)
        {
            Quaternion targetRotation = Quaternion.Euler(0,0,doorOpenAngle);
            transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation,smooth*Time.deltaTime);
        }
        else
        {
            Quaternion targetRotation2 = Quaternion.Euler(0,0,doorCloseAngle);
            transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation2,smooth*Time.deltaTime);
        
        }
    }
}
