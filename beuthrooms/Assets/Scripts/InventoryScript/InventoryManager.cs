using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;
    public List<Item> Items = new List<Item>();

    public Transform ItemContent;
    public GameObject InventoryItem;

    
    public InventoryItemController[] InventoryItems;

    private void Awake()
    {
        Instance = this;
    }
     void Update()
    {
        if(Input.GetKeyDown(KeyCode.I)){
            foreach (Transform child in ItemContent)
            {
                Destroy(child.gameObject);
            }
            foreach (var item in Items)
            {
                GameObject obj = Instantiate(InventoryItem, ItemContent);
                var itemName = obj.transform.Find("ItemName").GetComponent<Text>();
                var itemIcon = obj.transform.Find("ItemIcon").GetComponent<Image>();

                itemName.text = item.itemName;
                itemIcon.sprite = item.icon;
            }
            print(InventoryItems);
            SetInventoryItems();
        }
    }
    public void Add(Item item)
    {
        Items.Add(item);
    }
    
     public void Remove(Item item)
    {
        Items.Remove(item);
    }
    
    public void SetInventoryItems()
    {
        InventoryItems = ItemContent.GetComponentsInChildren<InventoryItemController>();

        foreach (var itemController in InventoryItems)
        {
            itemController.gameObject.SetActive(false);
        }
        for (int i = 0; i < Items.Count; i++)
        {
            if (i < InventoryItems.Length)
            {
                InventoryItems[i].gameObject.SetActive(true);
                InventoryItems[i].AddItem(Items[i]);
            }
            else
            {
                GameObject obj = Instantiate(InventoryItem, ItemContent);
                var itemController = obj.GetComponent<InventoryItemController>();
                itemController.AddItem(Items[i]);
                InventoryItems = ItemContent.GetComponentsInChildren<InventoryItemController>();
            }
        }
    }
}
