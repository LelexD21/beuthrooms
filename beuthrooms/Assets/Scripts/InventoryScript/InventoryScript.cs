using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryScript : MonoBehaviour
{
    [SerializeField] GameObject Inventory;
    [SerializeField] GameObject Overlay;
    Zettel zettel;


    private bool showInventory = false;
    void Start()
    {
        Inventory.gameObject.SetActive(false);
        Overlay.gameObject.SetActive(true);
        zettel = FindObjectOfType<Zettel>();

    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I) )
        {
            if(showInventory == false){
                Cursor.visible = true; 
                Cursor.lockState = CursorLockMode.None;
                Inventory.gameObject.SetActive(true);
                showInventory = true;
                Overlay.gameObject.SetActive(false);
            }
            else{
                Cursor.visible = false; 
                Cursor.lockState = CursorLockMode.Locked;
                Inventory.gameObject.SetActive(false);
                showInventory = false;
                Overlay.gameObject.SetActive(true);
                if(zettel)
                {
                    zettel.HidePanel(); 
                }

            }
        }
         if (Input.GetKeyDown(KeyCode.Escape))
        {
            if(showInventory == true){
                Cursor.visible = false; 
                Cursor.lockState = CursorLockMode.Locked;
                Inventory.gameObject.SetActive(false);
                showInventory = false;
                Overlay.gameObject.SetActive(true);
                if(zettel)
                {
                    zettel.HidePanel(); 
                }
            }
        }
    }
}
