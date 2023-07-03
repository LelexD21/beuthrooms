using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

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
        TextMeshProUGUI textMeshPro = text.GetComponent<TextMeshProUGUI>();
        switch(itemID)
                {
                    case 2:
                        textMeshPro.text = "Hallo ich bin Zettel EINS";
                        panel.SetActive(true);
                        break;
                    case 3:
                        textMeshPro.text = "Hallo ich bin Zettel ZWEI";
                        panel.SetActive(true);
                        break;
                    case 4:
                        textMeshPro.text = "Hallo ich bin Zettel DREI";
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
