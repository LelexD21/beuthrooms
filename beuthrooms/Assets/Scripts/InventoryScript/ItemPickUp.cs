using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class ItemPickUp : MonoBehaviour
{   
    public Item Item;
    public static event Action OnCollected;
    public float rotationSpeed = 50f;

    private bool isCollectible = false;

    private void Update()
    {
        transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);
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
            InventoryManager.Instance.Add(Item);
            OnCollected?.Invoke(); 
            Destroy(gameObject);
        }
    }
}
