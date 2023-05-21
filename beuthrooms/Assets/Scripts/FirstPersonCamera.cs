using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FirstPersonCamera : MonoBehaviour 
{
    //Camera Movement
    public float sensi = 3000f; 
    public Transform player;
    float xRotation = 0f;


    private void Start()
    {
        //Camera Movement
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        sensi = 3000f; 
    }

    private void Update()
    {
        //Camera Movement
        float mouseX = Input.GetAxis("Mouse X") * sensi * Time.deltaTime; 
        float mouseY = Input.GetAxis("Mouse Y") * sensi * Time.deltaTime;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f , 90);
        transform.localRotation = Quaternion.Euler(xRotation, 0f , 0f);
        player.Rotate(Vector3.up * mouseX);
    }
}