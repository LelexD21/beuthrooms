using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FirstPersonCamera : MonoBehaviour 
{
    //public Vector2 turn;
    public float sensi = 100f; 
    public Transform player;

    float xRotation = 0f;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    private void Update()
    {

        float mouseX = Input.GetAxis("Mouse X") * sensi * Time.deltaTime; 
        float mouseY = Input.GetAxis("Mouse Y") * sensi * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f , 90);

        transform.localRotation = Quaternion.Euler(xRotation, 0f , 0f);
        player.Rotate(Vector3.up * mouseX);

    }
}