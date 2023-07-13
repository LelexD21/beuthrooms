using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    private NavMeshAgent enemy;
    public Transform playerTarget;
    public float patrolRange = 10.0f;
    public float minPatrolDistance = 2.0f; // Mindestabstand zum Spieler während der Patrouille
    public float chaseRange = 20.0f;
    public int damage = 30;
    private Transform player;

    // Audio
    private AudioManager audioManager;

    private bool isChasing = false;
    private bool canMoveToPlayer = true;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        enemy = GetComponent<NavMeshAgent>();
        audioManager = GetComponent<AudioManager>();
    }

    private void Start()
    {
        StartCoroutine(EnemyMovementCoroutine());
    }

    private void Update()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, playerTarget.position);

        if (distanceToPlayer <= chaseRange)
        {
            if (!isChasing)
            {
                StartChasing();
                OpenDoor(); // Hier wird die OpenDoor()-Funktion aufgerufen
            }

            ChasePlayer();
        }
        else
        {
            if (isChasing)
            {
                StopChasing();
            }

            if (canMoveToPlayer)
            {
                MoveToPlayer();
            }
        }

        enemy.nextPosition = transform.position;
    }

    private void StartChasing()
    {
        isChasing = true;
        //audioManager.StartChasing();
    }

    private void StopChasing()
    {
        isChasing = false;
        //audioManager.StopChasing();
    }

    private void ChasePlayer()
    {
        enemy.SetDestination(playerTarget.position);
    }

    private void MoveToPlayer()
    {
        StartCoroutine(EnemyMovementCoroutine());
    }

    private IEnumerator EnemyMovementCoroutine()
    {
        canMoveToPlayer = false;

        // Bewegung für 15 Sekunden
        float timer = 0f;
        while (timer < 15f)
        {
            // Generiere einen zufälligen Punkt innerhalb des Patrouillenbereichs
            Vector3 randomDirection = GetRandomPointInPatrolRange();

            // Berechne den Abstand zum Spieler
            float distanceToPlayer = Vector3.Distance(randomDirection, player.position);

            // Überprüfe, ob der Abstand zum Spieler größer als der Mindestpatrouillenabstand ist
            if (distanceToPlayer > minPatrolDistance)
            {
                NavMeshHit hit;
                if (NavMesh.SamplePosition(randomDirection, out hit, patrolRange, NavMesh.AllAreas))
                {
                    enemy.SetDestination(hit.position);
                }
            }

            // Warte eine kurze Zeit, bevor der nächste Punkt generiert wird
            yield return new WaitForSeconds(3.0f);

            timer += 0.5f;
        }

        // Nach 15 Sekunden Zum Spieler bewegen
        enemy.SetDestination(playerTarget.position);

        yield return new WaitForSeconds(15f);

        canMoveToPlayer = true;
    }

    private Vector3 GetRandomPointInPatrolRange()
    {
        Vector3 randomDirection = Random.insideUnitSphere * (patrolRange + 5.0f);
        randomDirection += transform.position;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDirection, out hit, patrolRange, NavMesh.AllAreas))
        {
            // Versuche, den zufälligen Punkt näher an der Mitte des NavMesh zu platzieren
            NavMeshPath path = new NavMeshPath();
            if (NavMesh.CalculatePath(transform.position, hit.position, NavMesh.AllAreas, path))
            {
                Vector3[] corners = path.corners;
                if (corners.Length >= 2)
                {
                    float distanceToMidpoint = Vector3.Distance(corners[0], corners[corners.Length / 2]);
                    float distanceToHit = Vector3.Distance(transform.position, hit.position);
                    if (distanceToMidpoint < distanceToHit)
                    {
                        return corners[corners.Length / 2];
                    }
                }
            }

            return hit.position;
        }

        return transform.position;
    }

    private void OpenDoor()
    {
        // Finde alle Türen mit dem Tag "Door"
        GameObject[] doors = GameObject.FindGameObjectsWithTag("Door");

        // Durchlaufe alle Türen
        foreach (GameObject door in doors)
        {
            DoorScript doorScript = door.GetComponent<DoorScript>();

            // Überprüfe, ob die Tür den gewünschten Index hat und sich in der Nähe des Feindes befindet
            if (doorScript != null && doorScript.index == 0 && Vector3.Distance(transform.position, door.transform.position) < patrolRange)
            {
                doorScript.ChangeDoorState();
            }
        }
    }

    /*private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            BarManager playerBar = FindObjectOfType<BarManager>();
            if (playerBar != null)
            {
                playerBar.TakeDamage(damage);
            }
        }
    }*/

    private void OnCollisionEnter(Collision collision){         
        if (collision.gameObject.CompareTag("Player")){             
            BarManager playerBar = FindObjectOfType<BarManager>();             
            if (playerBar != null){                 
                playerBar.TakeDamage(damage);   }         
            }     
        }
}
