using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BarManager : MonoBehaviour
{
    public Image healthbar;
    public float healthamount = 100f;
    public Image staminaBar;
    public float staminaamount = 5f;
    private float maxStamina = 5f;

    void Start()
    {
        UpdateStaminaBar();
    }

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
        UpdateStaminaBar();   
    }

    public void LoseStamina(float stamina){
        staminaamount -= stamina;
        staminaamount = Mathf.Clamp(staminaamount, 0f, maxStamina);
        staminaBar.fillAmount = staminaamount / 5f;
    }

    public void FillStamina(float stamina){
        staminaamount += stamina;
        staminaamount = Mathf.Clamp(staminaamount, 0f, maxStamina);
        UpdateStaminaBar();
    }

     private void UpdateStaminaBar()
    {
        staminaBar.fillAmount = staminaamount / maxStamina;
    }
}
