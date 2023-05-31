using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab; // Der Spieler-Präfab
    private GameObject currentPlayer; // Referenz auf den aktuellen Spieler

    private void Awake()
    {
        if (FindObjectOfType<PlayerSpawner>() != this)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    private void Start()
    {
        SpawnPlayer();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) // Beispiel-Taste zum Respawnen des Spielers
        {
            RespawnPlayer();
        }
    }

    private void SpawnPlayer()
    {
        if (playerPrefab != null)
        {
            if (currentPlayer != null)
            {
                Destroy(currentPlayer);
            }

            currentPlayer = Instantiate(playerPrefab, transform.position, transform.rotation);
        }
        else
        {
            Debug.LogWarning("Player prefab is not assigned in the PlayerSpawner script.");
        }
    }

    private void RespawnPlayer()
    {
        if (currentPlayer != null)
        {
            Destroy(currentPlayer);
        }
        SpawnPlayer();
    }
}