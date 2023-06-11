using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Zettel : MonoBehaviour
{
    public GameObject panel; // Referenz auf das Panel

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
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
