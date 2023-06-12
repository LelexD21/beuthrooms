using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;
    public List<Item> Items = new List<Item>();
    FirstPersonController controller;

    public Transform ItemContentRight;
    public Transform ItemContentLeft;
    public GameObject InventoryItem;

    public InventoryItemController[] InventoryItemsRight;
    public InventoryItemController[] InventoryItemsLeft;

    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        controller = FindObjectOfType<FirstPersonController>();
        SetInventoryItems();
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I) || Input.GetKeyDown(KeyCode.Escape))
        {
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
                    GameObject obj = Instantiate(InventoryItem, ItemContentLeft);
                    var itemName = obj.transform.Find("ItemName").GetComponent<Text>();
                    var itemIcon = obj.transform.Find("ItemIcon").GetComponent<Image>();

                    itemName.text = item.itemName;
                    itemIcon.sprite = item.icon;
                }
                else
                {
                    GameObject obj = Instantiate(InventoryItem, ItemContentRight);
                    var itemName = obj.transform.Find("ItemName").GetComponent<Text>();
                    var itemIcon = obj.transform.Find("ItemIcon").GetComponent<Image>();
                    itemName.text = item.itemName;
                    itemIcon.sprite = item.icon;
                }
            }
            SetInventoryItems();
        }
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Item belastoItem = Items.Find(item => item.itemType == Item.ItemType.Belasto);
            if (belastoItem != null)
            {
                controller.IncreaseStamina(500);
                Remove(belastoItem);
                SetInventoryItems();
            }
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            Item clubMathItem = Items.Find(item => item.itemType == Item.ItemType.ClubMath);
            if (clubMathItem != null)
            {
                controller.IncreaseStamina(500);
                Remove(clubMathItem);
                SetInventoryItems();
            }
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
        InventoryItemsRight = ItemContentRight.GetComponentsInChildren<InventoryItemController>();
        InventoryItemsLeft = ItemContentLeft.GetComponentsInChildren<InventoryItemController>();
     // Lösche die aktuellen Items in den Listen
    foreach (var item in InventoryItemsRight)
    {
        Destroy(item.gameObject);
    }
    foreach (var item in InventoryItemsLeft)
    {
        Destroy(item.gameObject);
    }

        // Leere die Listen
        InventoryItemsRight = new InventoryItemController[0];
        InventoryItemsLeft = new InventoryItemController[0];

        // Sortiere die Items in die entsprechenden Listen
        foreach (var item in Items)
        {
            if (item.itemType == Item.ItemType.Zettel)
            {
                GameObject obj = Instantiate(InventoryItem, ItemContentLeft);
                var itemName = obj.transform.Find("ItemName").GetComponent<Text>();
                var itemIcon = obj.transform.Find("ItemIcon").GetComponent<Image>();
                itemName.text = item.itemName;
                itemIcon.sprite = item.icon;

                // Füge das erstellte Item zur Item-Liste hinzu
                var inventoryItem = obj.GetComponent<InventoryItemController>();
                Array.Resize(ref InventoryItemsLeft, InventoryItemsLeft.Length + 1);
                InventoryItemsLeft[InventoryItemsLeft.Length - 1] = inventoryItem;
            }
            else
            {
                GameObject obj = Instantiate(InventoryItem, ItemContentRight);
                var itemName = obj.transform.Find("ItemName").GetComponent<Text>();
                var itemIcon = obj.transform.Find("ItemIcon").GetComponent<Image>();
                itemName.text = item.itemName;
                itemIcon.sprite = item.icon;

                // Füge das erstellte Item zur Item-Liste hinzu
                var inventoryItem = obj.GetComponent<InventoryItemController>();
                Array.Resize(ref InventoryItemsRight, InventoryItemsRight.Length + 1);
                InventoryItemsRight[InventoryItemsRight.Length - 1] = inventoryItem;
            }
        }
    }
}

