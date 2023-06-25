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
       item = newItem;
    }
    
   public void UseItem()
    {
        Debug.Log(item);
        if(item)
        {
            if(item.itemType == Item.ItemType.Zettel)
            {
                 print("Hallo ID hier");
                 print(item.id);
                 zettel.ShowPanel(item.id); 
            }
            else
            {
                switch(item.itemType)
                {
                    case Item.ItemType.ClubMath:
                        controller.IncreaseStamina(500);
                        break;
                    case Item.ItemType.Belasto:
                        controller.IncreaseHealth(5);
                        break;
                    default:
                            break;
                }
                RemoveItem();

            }
        }
    }

}
