using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class QuestManager : MonoBehaviour
{
    private int zettelAnzahl = 0;

    void Start()
    {

    }
    void Update()
    {
        
    }
    
    public void IncreaseZettelNumber()
    {
       zettelAnzahl++;
       print(zettelAnzahl);
    }
    
}
