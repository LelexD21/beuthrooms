using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    private NavMeshAgent enemy;
    public Transform PlayerTarget;
    public float range = 10.0f;

    void Start()
    {
       enemy = GetComponent<NavMeshAgent>(); 
    }

    // Update is called once per frame
    void Update()
    {
      if(IsPlayerVisible()){
        Verfolging();
      }  
      else {
        Patrolling();
      }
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
}
