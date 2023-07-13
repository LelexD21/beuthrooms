using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QuestManager : MonoBehaviour
{
    public int zettelZiel = 5; 
    public Item itemQM;
    private bool isItemAdded = false;
    private int lastZettelId = -1; 

    void Start()
    {

    }

    void Update()
    {

    }

    public void currentZettelAnzahl()
    {
        int zettelCount = InventoryManager.Instance.GetZettelCount();
        if(itemQM != null)
        {
            if (zettelCount >= zettelZiel && !isItemAdded)
            {
                Debug.Log("hallo bin hier hier " + itemQM.id);
                itemQM.value = 3;
                lastZettelId = itemQM.id;
                InventoryManager.Instance.addKey(itemQM);
                isItemAdded = true;
            }
            else
            {
                Debug.Log("Key ist NULL!");
            }
        }
    }
    public int getlastZettelId()
    {
        return zettelZiel;
    }
}