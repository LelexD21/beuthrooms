using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Collectible : MonoBehaviour
{
    public static event Action OnCollected;
    
    private bool isCollectible = false;


    // Update is called once per frame
    void Update()
    {
        transform.localRotation = Quaternion.Euler(90f, Time.time * 100f, 0);
    }
    private void OnEnable()
    {
        isCollectible = true;
    }
    private void OnDisable()
    {
        isCollectible = false;
    }
    public void Collect()
    {
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isCollectible = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isCollectible = false;
        }
    }
    public void OnCollectKeyPressed()
    {
        if (isCollectible)
        {
            Collect();
            OnCollected?.Invoke(); 
        }
    }
}
