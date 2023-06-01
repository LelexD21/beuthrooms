using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab; // Der Spieler-Präfab
    private GameObject currentPlayer; // Referenz auf den aktuellen Spieler
    public Transform groundCheck;
    private void Awake()
    {
        FindGroundCheck();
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
    private bool IsGrounded()
    {
        RaycastHit hit;
        float groundDistance = 0.2f; // Die Distanz, um den Boden zu überprüfen (angepasst je nach Spiel)
        Vector3 rayOrigin = transform.position + (Vector3.up * 0.1f); // Offset vom Spieler zum Bodencheck (angepasst je nach Spiel)

        if (Physics.Raycast(rayOrigin, Vector3.down, out hit, groundDistance))
        {
            return true; // Der Spieler steht auf dem Boden
        }
        else
        {
            return false; // Der Spieler steht nicht auf dem Boden
        }
    }

    private void FindGroundCheck()
{
    Transform groundCheckTransform = transform.Find("GroundCheck");
    if (groundCheckTransform != null)
    {
        groundCheck = groundCheckTransform;
    }
    else
    {
        Debug.LogWarning("GroundCheck object not found. Make sure it is a child of the Player object.");
    }
}

}