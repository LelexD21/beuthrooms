using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;
    public List<Item> Items = new List<Item>();
    public Transform ItemContentRight;
    public Transform ItemContentLeft;
    public GameObject InventoryItem;
    public InventoryItemController[] InventoryItemsRight;
    public InventoryItemController[] InventoryItemsLeft;
    FirstPersonController controller;
    QuestManager questManager;



    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        controller = FindObjectOfType<FirstPersonController>();
        SetInventoryItems();
        questManager = FindObjectOfType<QuestManager>();

    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I) || Input.GetKeyDown(KeyCode.Escape))
        {
            SetInventoryItems();
            foreach (Transform child in ItemContentRight)
            {
                Destroy(child.gameObject);
            }
            foreach (Transform child in ItemContentLeft)
            {
                Destroy(child.gameObject);
            }
            foreach (var item in Items)
            {
                if (item.itemType == Item.ItemType.Zettel)
                {
                    GameObject obj = Instantiate(InventoryItem, ItemContentRight);
                    var itemName = obj.transform.Find("ItemName").GetComponent<Text>();
                    var itemIcon = obj.transform.Find("ItemIcon").GetComponent<Image>();

                    itemName.text = item.itemName;
                    itemIcon.sprite = item.icon;
                }
                else
                {
                    GameObject obj = Instantiate(InventoryItem, ItemContentLeft);
                    var itemName = obj.transform.Find("ItemName").GetComponent<Text>();
                    var itemIcon = obj.transform.Find("ItemIcon").GetComponent<Image>();
                    itemName.text = item.itemName;
                    itemIcon.sprite = item.icon;
                }
            }
        }
        if(Input.GetKeyDown(KeyCode.Q))
        {
            Item belastoItem = Items.Find(item => item.itemType == Item.ItemType.Belasto);
            if (belastoItem != null)
            {
                controller.IncreaseHealth(belastoItem.value);
                Remove(belastoItem);
            }
        }
        if(Input.GetKeyDown(KeyCode.R))
        {
            Item clubMathItem = Items.Find(item => item.itemType == Item.ItemType.ClubMath);
            if (clubMathItem != null)
            {
                controller.IncreaseStamina(clubMathItem.value);
                Remove(clubMathItem);
            }
        }
    }
    public void Add(Item item)
    {
        questManager.currentZettelAnzahl();
        Items.Add(item); //Fügt Item in die Liste der Items aus aus der dann Inventar erstellt wird
    }
    public void Remove(Item item)
    {
        Items.Remove(item);
    }
    public void SetInventoryItems()
    {
        InventoryItemsRight = ItemContentRight.GetComponentsInChildren<InventoryItemController>();
        InventoryItemsLeft = ItemContentLeft.GetComponentsInChildren<InventoryItemController>();

        foreach (var itemController in InventoryItemsRight)
        {
            itemController.gameObject.SetActive(false);
            
        }

        foreach (var itemController in InventoryItemsLeft)
        {
            itemController.gameObject.SetActive(false);
        }

        for (int i = 0; i < Items.Count; i++)
        {
        if (Items[i].itemType == Item.ItemType.Zettel)
        {
            if (i < InventoryItemsRight.Length)
            {
                InventoryItemsRight[i].gameObject.SetActive(true);
                InventoryItemsRight[i].AddItem(Items[i]);
            }
            else
            {
                GameObject obj = Instantiate(InventoryItem, ItemContentRight);
                var itemController = obj.GetComponent<InventoryItemController>();
                itemController.AddItem(Items[i]);
                InventoryItemsRight = ItemContentRight.GetComponentsInChildren<InventoryItemController>();
            }
        }
        else
        {
            if (i < InventoryItemsLeft.Length)
            {
                InventoryItemsLeft[i].gameObject.SetActive(true);
                InventoryItemsLeft[i].AddItem(Items[i]);
            }
            else
            {
                GameObject obj = Instantiate(InventoryItem, ItemContentLeft);
                var itemController = obj.GetComponent<InventoryItemController>();
                itemController.AddItem(Items[i]);
                InventoryItemsLeft = ItemContentLeft.GetComponentsInChildren<InventoryItemController>();
            }
        }
    }
}
public int GetZettelCount()
{
    int zettelCount = 0;

    foreach (var item in Items)
    {
        if (item.itemType == Item.ItemType.Zettel)
        {
            zettelCount++;
        }
    }

    return zettelCount;
}
    public void addKey(Item itemKey)
    {  
        Items.Add(itemKey);
    }
}
