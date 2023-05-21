using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Flashlight : MonoBehaviour
{
    [SerializeField] GameObject FlashlightLight;
    private bool flashlightOn = false;

    void Start()
    {
        FlashlightLight.gameObject.SetActive(false);
    }
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.F))
        {
            if(flashlightOn == false)
            {
                FlashlightLight.gameObject.SetActive(true);
                flashlightOn = true;
            }
            else
            {
                FlashlightLight.gameObject.SetActive(false);
                flashlightOn = false;
            }
        }
    }
}
