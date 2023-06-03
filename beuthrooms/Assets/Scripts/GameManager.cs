using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private Player player;
    private EnemyAi monster;
    // Start is called before the first frame update
    void Start()
    {
       player = GameObject.FindObjectOfType<Player>();
       monster = GameObject.FindObjectOfType<EnemyAi>(); 
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
