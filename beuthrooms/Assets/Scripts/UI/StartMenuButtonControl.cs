using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuButtonControl : MonoBehaviour
{
    
    // Neues Game
    public void newGame()
    {
        
        Debug.Log("New Game wurde geklickt");
        SceneManager.LoadScene("TestScene"); 

        //SceneManager.LoadScene("Main", LoadSceneMode.Additive); // loading second scene into the existent one
    }

    // Spiel fortfahren
    public void continueGame()
    {

       // private GameObject savedGameText;
        
        // yet to be implemented
        /**
         * If kein spielstand ->
         * savedGameText.SetActive(true);
         * Else If spielstand da ->
         * SceneManager.LoadScene("SavedScene") oder so
         */
    }

    // Einstellungen
    public void openOptions()
    {
        SceneManager.LoadScene("Options"); 
    }

    // Spiel beenden
    public void exitGame()
    {
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false; // for game in unity editor
        #else
                            Application.Quit(); // for build
        #endif
    }
}
