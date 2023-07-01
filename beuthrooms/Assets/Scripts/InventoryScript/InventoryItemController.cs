using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class InventoryItemController : MonoBehaviour
{
    public Item item;
    FirstPersonController controller;
    Zettel zettel;
    QuestManager questManager;

    void Start()
    {
        controller = FindObjectOfType<FirstPersonController>();
        zettel = FindObjectOfType<Zettel>();
        questManager = new QuestManager();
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
                questManager.currentZettelAnzahl();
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
                    default:
                            break;
                }
                RemoveItem();

            }
        }
    }

}
