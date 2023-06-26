using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Zettel : MonoBehaviour
{
    public GameObject panel; 
    public GameObject text;
    
    void Start()
    {
        
    }
    void Update()
    {
    }
    public void ShowPanel(int itemID)
    {
        //TextMeshProUGUI newText = text.GetComponent<TextMeshProUGUI>();
        switch(itemID)
                {
                    case 2:
                        panel.SetActive(true);
                        break;
                    case 3:
                        panel.SetActive(true);
                        break;
                    case 4:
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
