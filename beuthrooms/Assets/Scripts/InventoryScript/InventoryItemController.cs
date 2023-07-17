using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class InventoryItemController : MonoBehaviour
{
    public Item item;
    FirstPersonController controller;
    Flashlight flashlight;
    Zettel zettel;

    void Start()
    {
        controller = FindObjectOfType<FirstPersonController>();
        zettel = FindObjectOfType<Zettel>();
        flashlight = FindObjectOfType<Flashlight>();

    }
    void Update()
    {
        
    }
    public void RemoveItem()
    {
       InventoryManager.Instance.Remove(item);
       Destroy(gameObject);
    }
    
    public void AddItem(Item newItem)
    {
        item = newItem;  //Fügt Item in der Inventar liste ein
    }
    
   public void UseItem()
    {
        if(item)
        {
            if(item.itemType == Item.ItemType.Zettel)
            {
                zettel.ShowPanel(item.id); 
            }
            else
            {
                switch(item.itemType)
                {
                    case Item.ItemType.ClubMath:
                        controller.IncreaseStamina(item.value);
                        break;
                    case Item.ItemType.Belasto:
                        controller.IncreaseHealth(item.value);
                        break;
                    case Item.ItemType.Key:
                        KeyInventory.keys[item.value]= true;
                        break;
                    case Item.ItemType.Batterie:
                        flashlight.IncreaseBatteryLife(item.value);
                        break;
                    default:
                            break;
                }
                RemoveItem();

            }
        }
    }
}
