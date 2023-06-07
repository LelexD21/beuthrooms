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
        if(item)
        {
              switch(item.itemType)
        {
            case Item.ItemType.ClubMath:
                controller.IncreaseStamina(500);
                RemoveItem();
                break;
            case Item.ItemType.Belasto:
                controller.IncreaseHealth(5);
                RemoveItem();
                break;
            case Item.ItemType.Zettel:
                    zettel.ShowPanel(); 
                    break;
            default:
                    break;
        }
        }
    }
}
