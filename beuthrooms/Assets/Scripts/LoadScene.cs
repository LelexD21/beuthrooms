using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadScene : MonoBehaviour
{
    /*private bool collided = false;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("End"))
        {
            collided = true;
            SceneManager.LoadScene("EndGameScene");
        }
    }*/
    public GameObject canvasObject;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            canvasObject.SetActive(true);
        }
    }
}
