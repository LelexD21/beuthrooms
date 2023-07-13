using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class ItemPickUp : MonoBehaviour
{   
    public Item Item;
    public AudioManager audioManager;
    public static event Action OnCollected;
    public float rotationSpeed = 50f;
    private bool isCollectible = false;
    private bool isRoate = false;
    public int IdKey;

    private void Update()
    {
        if(isRoate){
            transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);
        }
    }
     void Start()
    {
        audioManager = FindObjectOfType<AudioManager>();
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
            isRoate = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isCollectible = false;
            isRoate = false;

        }
    }
    public void OnCollectKeyPressed()
    {
        if (isCollectible)
        {
            Collect();
            if(Item.itemType == Item.ItemType.Key)
            {
                Debug.Log("Pickup" + IdKey);
                 KeyInventory.keys[IdKey]= true;
            }
            else{
            InventoryManager.Instance.Add(Item);
            OnCollected?.Invoke();
            audioManager.PlayPickUp(); 
            Destroy(gameObject);
            }
        }
    }
}
