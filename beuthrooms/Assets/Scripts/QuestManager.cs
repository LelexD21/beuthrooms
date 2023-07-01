using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class QuestManager : MonoBehaviour
{

    void Start()
    {

    }
    void Update()
    {
        
    }
    public void currentZettelAnzahl()
    {
        int zettelCount = InventoryManager.Instance.GetZettelCount();
        Debug.Log("Anzahl der Zettel: " + zettelCount);
    }
    
}
