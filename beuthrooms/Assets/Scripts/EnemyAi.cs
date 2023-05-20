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

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
      float distanceToPlayer = Vector3.Distance(transform.position, player.position);
      if(distanceToPlayer <= detectionRadius){
        isPlayerInRange = true;
      } else {
        isPlayerInRange = false;
      }

      if(isPlayerInRange){
        Vector3 direction = (player.position - transform.position).normalized;
        transform.position += direction * speed * Time.deltaTime;
     
        //ChatGPT Code
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, detectionRadius, obstacleLayer);
            if (hit.collider != null)
            {
                // Ein Hindernis wurde erkannt, also weiche aus
                Vector3 avoidanceDirection = Vector3.Reflect(direction, hit.normal);
                transform.position += avoidanceDirection * speed * Time.deltaTime;
            }
            else
            {
                // Kein Hindernis im Weg, bewege dich direkt zum Spieler
                transform.position += direction * speed * Time.deltaTime;
            }
      }
    }
}
