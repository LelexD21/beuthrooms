using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    private NavMeshAgent enemy;
    public Transform PlayerTarget;
    public float range = 10.0f;
    public int damage = 30;
    private Transform player;

    //Audio
    public AudioManager audioManager;

    void Start()
    {
       player = GameObject.FindGameObjectWithTag("Player").transform;
       enemy = GetComponent<NavMeshAgent>(); 
       audioManager = GetComponent<AudioManager>();
    }

    // Update is called once per frame
    void Update()
    {
      if(IsPlayerVisible()){
        Verfolging();
        audioManager.StartChasing();
      }  
      else {
        Patrolling();
        audioManager.StopChasing();
      }

       enemy.nextPosition = transform.position;
    }

    public void Verfolging(){
        enemy.SetDestination(PlayerTarget.position);
    }

    public void Patrolling(){
        Vector3 randomDirection = Random.insideUnitSphere * range;
        randomDirection += transform.position;
        NavMeshHit hit;

        if (NavMesh.SamplePosition(randomDirection, out hit, range, NavMesh.AllAreas))
        {
            NavMeshPath path = new NavMeshPath();
            enemy.CalculatePath(hit.position, path);

            if (path.status == NavMeshPathStatus.PathComplete)
            {
                enemy.SetDestination(hit.position);
            }
            else
            {
                Invoke("Patrolling", 0.5f); // Versuche erneut, eine gültige Position zu finden
            }
        }
        else
        {
            Invoke("Patrolling", 0.5f); // Versuche erneut, eine gültige Position zu finden
        }
        /*if(enemy.remainingDistance <= enemy.stoppingDistance){
            Vector3 randomDirection = Random.insideUnitSphere * range;
            randomDirection += transform.position;
            NavMeshHit hit;
            NavMesh.SamplePosition(randomDirection, out hit, range, NavMesh.AllAreas);

            enemy.SetDestination(hit.position);
        }*/
    }

    private bool IsPlayerVisible(){
        float distanceToPlayer = Vector3.Distance(transform.position, PlayerTarget.position);
        return distanceToPlayer <= range;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            BarManager playerBar = collision.gameObject.GetComponent<BarManager>();
            if (player != null)
            {
                 playerBar.TakeDamage(damage);
            }
        }
    }
}
