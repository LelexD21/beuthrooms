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
    public void ShowPanel()
    {
        panel.SetActive(true);
    }
    public void HidePanel()
    {
        panel.SetActive(false);
        print("Bin hier");
    }
}
