using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAi : MonoBehaviour
{
    public float speed = 3f;
    public float detectionRadius = 10f;
    public LayerMask obstacleLayer;
    private  bool isPlayerInRange = false;
    private Transform player;
    private Vector3 randomDestination;
    private bool isMoving;

    public int damage = 10;
    public float attackInt = 1f;
    private float attackTime;

    // Start is called before the first frame update
    void Start()
    {
        //SpawnRandomly();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        randomDestination = transform.position; 
    }

    // Update is called once per frame
   private void Update()
    {
    float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        if (distanceToPlayer <= detectionRadius)
        {
            isPlayerInRange = true;
            isMoving = false;

            // Überprüfen, ob es Zeit für den nächsten Angriff ist
            if (attackTime >= attackInt)
            {
                AttackPlayer();
                attackTime = 0f;
            }
            else
            {
                attackTime += Time.deltaTime;
            }
        }
        else
        {
            isPlayerInRange = false;
            attackTime = 0f;
        }

        if (isPlayerInRange)
        {
            Vector3 direction = (player.position - transform.position).normalized;

            RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, detectionRadius, obstacleLayer);
            if (hit.collider != null)
            {
                Vector3 avoidanceDirection = Vector3.Reflect(direction, hit.normal);
                transform.position += avoidanceDirection * speed * Time.deltaTime;
            }
            else
            {
                transform.position += direction * speed * Time.deltaTime;
            }
        }
        else
        {
            if (!isMoving)
            {
                // Zufälliges Ziel setzen
                randomDestination = GetRandomDestination();
                isMoving = true;
            }

            // Zum zufälligen Ziel bewegen
            Vector3 direction = (randomDestination - transform.position).normalized;
            transform.position += direction * speed * Time.deltaTime;

            // Überprüfen, ob das Ziel erreicht wurde
            float distanceToDestination = Vector3.Distance(transform.position, randomDestination);
            if (distanceToDestination < 0.5f)
            {
                isMoving = false;
            }
        }
    }
    
    private Vector3 GetRandomDestination()
    {
        //Bereich indem sich das Monster bewegt
        float minX = -100f;
        float maxX = 100f;
        float minY = -1e0f;
        float maxY = 100f;

        float randomX = Random.Range(minX, maxX);
        float randomY = Random.Range(minY, maxY);

        Vector3 randomDestination = new Vector3(randomX, randomY, transform.position.z);
        return randomDestination;
    }

    private void SpawnRandomly(){
        float spawnminX = -100f;
        float spawnmaxX = 100f;
        float spawnminY = -1e0f;
        float spawnmaxY = 100f;

        float randomSpawnX = Random.Range(spawnminX, spawnmaxX);
        float randomSpawnY = Random.Range(spawnminY, spawnmaxY);
    }

    //Attack Method
    private void AttackPlayer(){
        /*PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
        }*/
    }
}

    

