using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryScript : MonoBehaviour
{
    [SerializeField] GameObject Inventory;
    [SerializeField] GameObject Overlay;

    private bool showInventory = false;

    void Start()
    {
        Inventory.gameObject.SetActive(false);
        Overlay.gameObject.SetActive(true);

    }
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.T))
        {
            if(showInventory == false){
                Inventory.gameObject.SetActive(true);
                showInventory = true;
                Overlay.gameObject.SetActive(false);
            }
            else{
                Inventory.gameObject.SetActive(false);
                showInventory = false;
                Overlay.gameObject.SetActive(true);

            }
          
        }
    }
}
