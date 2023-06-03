using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public int health = 100;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamage(int damage){
        health -= damage;
        if (health <= 0)
        {
            Debug.Log("Der Spieler ist gestorben.");
        }
        else
        {
            Debug.Log("Der Spieler hat noch " + health + " Leben.");
        }
    }

    public bool isAlive(){
        return health > 0;
    }
}
