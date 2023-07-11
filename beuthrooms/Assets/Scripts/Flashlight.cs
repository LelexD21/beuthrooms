using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Flashlight : MonoBehaviour
{
    [SerializeField] GameObject FlashlightLight;
    private bool flashlightOn = false;
    public float batterie = 5.0f;
    public float batterieMax = 10.0f;


    void Start()
    {
        FlashlightLight.gameObject.SetActive(false);
        Collectible.OnCollected += IncreaseBatteryLife;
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
        if(flashlightOn)
        {
            batterie = Mathf.Clamp(batterie - (1.0f * Time.deltaTime), 0.0f, batterieMax);
            if(batterie == 0.0f)
            {
                FlashlightLight.gameObject.SetActive(false);
                flashlightOn = false;
            }
        }
    }
    private void IncreaseBatteryLife()
    {
        batterie += 5.0f;
        batterie = Mathf.Clamp(batterie, 0.0f, batterieMax);
    }
}