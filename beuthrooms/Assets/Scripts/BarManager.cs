using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BarManager : MonoBehaviour
{
    public Image healthbar;
    public float healthamount = 100f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       if(healthamount <= 0){
            SceneManager.LoadScene("DeathScreen");
        } 
    }

    public void TakeDamage(float damage){
        healthamount -= damage;
        healthbar.fillAmount = healthamount / 100f;
    }

    public void Heal(float healing){
        healthamount += healing;
        healthamount = Mathf.Clamp(healthamount, 0, 100);
        healthbar.fillAmount = healthamount / 100f;

        
    }
}
