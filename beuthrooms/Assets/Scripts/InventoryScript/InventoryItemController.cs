using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class InventoryItemController : MonoBehaviour
{
    public Item item;
    FirstPersonController controller;
    Zettel zettel;

    void Start()
    {
        controller = FindObjectOfType<FirstPersonController>();
        zettel = FindObjectOfType<Zettel>();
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
        Debug.Log(item);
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
                        Debug.Log("keyId_ " + item.value);
                        KeyInventory.keys[item.value]= true;
                        break;
                    default:
                            break;
                }
                RemoveItem();

            }
        }
    }
}
