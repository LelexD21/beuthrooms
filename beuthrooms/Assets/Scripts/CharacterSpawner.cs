using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterSpawner : MonoBehaviour
{

    public GameObject monsterPrefab;
    public GameObject playerPrefab;

    private GameObject playerInstance;
    private GameObject monsterInstance;
    public float spawnInterval = 5f;
    public float spawnRadius = 10f;
    public Transform playerSpawnPoint;
    private float spawnTimer = 0f;
    private bool isMonsterSpawned = true;

    private void Start()
    {  
        SpawnPlayer();
        SpawnMonster();
    }
 
   /* void Update()
    {
       if (!isMonsterSpawned)
        {
            spawnTimer += Time.deltaTime;

            if (spawnTimer >= spawnInterval)
            {
                SpawnMonster();
                spawnTimer = 0f;
            }
        }
    }*/

    private void SpawnMonster(){
       if (monsterInstance != null)
        {
            Destroy(monsterInstance); // Falls ja, den vorhandenen Spieler zerstören
        }
    }

    private void SpawnPlayer(){
        if (playerInstance != null)
        {
            Destroy(playerInstance); // Falls ja, den vorhandenen Spieler zerstören
        }
    }

    private Vector3 GetRandomPos(){
        Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
        Vector3 randomPosition = new Vector3(randomCircle.x, 0f, randomCircle.y) + transform.position;

        return randomPosition;
    }
}
