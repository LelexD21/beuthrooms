using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadScene : MonoBehaviour
{
    public GameObject canvasObject;

    private void Update()
    {
       
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("End"))
        {
           // SceneManager.LoadScene("EndGameScene"); //Geht nicht
            canvasObject.SetActive(true); //Geht
        }
    }
}
