using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryScript : MonoBehaviour
{
    [SerializeField] GameObject Inventory;
    [SerializeField] GameObject Overlay;
    Zettel zettel;

    public AudioManager audioManager;


    private bool showInventory = false;
    void Start()
    {
        Inventory.gameObject.SetActive(false);
        Overlay.gameObject.SetActive(true);
        zettel = FindObjectOfType<Zettel>();
        audioManager = FindObjectOfType<AudioManager>();


    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I) )
        {
            if(showInventory == false){
                audioManager.PlayInventoryOpen();
                Cursor.visible = true; 
                Time.timeScale = 0f;
                Cursor.lockState = CursorLockMode.None;
                Inventory.gameObject.SetActive(true);
                showInventory = true;
                Overlay.gameObject.SetActive(false);
            }
            else{
                audioManager.PlayInventoryClose();
                Cursor.visible = false; 
                Time.timeScale = 1f;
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
                audioManager.PlayInventoryClose();
                Time.timeScale = 1f;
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
