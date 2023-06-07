using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class InventoryItemController : MonoBehaviour
{
    public Item item;
    FirstPersonController controller;

    void Start()
    {
        controller = GetComponent<FirstPersonController>();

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
    
    public void UseItem(Item newItem){
               item = newItem;
    print("Hallo, ich bin ein CodeStarter");

        if(item)
        {
              switch(item.itemType)
        {
            case Item.ItemType.ClubMath:
                controller.IncreaseStamina(5);
                break;
            case Item.ItemType.Belasto:
                controller.IncreaseHealth(5);
                break;
            case Item.ItemType.Zettel:
                break;
        }
        RemoveItem();
        }
    }


}
