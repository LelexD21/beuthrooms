using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Zettel : MonoBehaviour
{
    public GameObject panel; 
    void Start()
    {
        
    }
    void Update()
    {
    }
    public void ShowPanel( int itemID)
    {
        switch(itemID)
                {
                    case 2:
                        print("Geht 2");
                        panel.SetActive(true);
                        break;
                    case 3:
                        print("Geht 3");
                        panel.SetActive(true);
                        break;
                    case 4:
                        print("Geht 4");
                        panel.SetActive(true);
                        break;   
                    default:
                            break;
                }
    }
    public void HidePanel()
    {
        panel.SetActive(false);
    }
}
