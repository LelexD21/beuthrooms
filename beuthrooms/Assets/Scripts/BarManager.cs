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


    //Batterie
    public Flashlight flashlight;
    public float batterieWert = 0f;
    public float batterieMaxWert = 0f;
    public GameObject panel66;
    private bool isPanel66Visible = false;
    public GameObject panel33;
    private bool isPanel33Visible = false;
    public GameObject panel0;    
    private bool isPanel0Visible = false;

    void Start()
    {
        flashlight = FindObjectOfType<Flashlight>();
        batterieMaxWert = flashlight.batterieMax;
        UpdateStaminaBar();
    }

    void Update()
    {
       if(healthamount <= 0){
            SceneManager.LoadScene("DeathScreen");
        } 

        //Batterie 
        if (batterieWert != flashlight.batterie)
        {
            batterieWert = flashlight.batterie;
        }
        float batteriePercentage = batterieWert / batterieMaxWert;
        //panel66
        if (batteriePercentage < 0.66f && !isPanel66Visible)
        {
            panel66.SetActive(true);
            isPanel66Visible = true;
        }
        else if (batteriePercentage >= 0.66f && isPanel66Visible)
        {
            panel66.SetActive(false);
            isPanel66Visible = false;
        }
        //panel33
        if (batteriePercentage < 0.33f && !isPanel33Visible)
        {
            panel33.SetActive(true);
            isPanel33Visible = true;
        }
        else if (batteriePercentage >= 0.33f && isPanel33Visible)
        {
            panel33.SetActive(false);
            isPanel33Visible = false;
        }        
        //panel0
          if (batteriePercentage < 0.1f && !isPanel0Visible)
        {
            panel0.SetActive(true);
            isPanel0Visible = true;
        }
        else if (batteriePercentage >= 0.1f && isPanel0Visible)
        {
            panel0.SetActive(false);
            isPanel0Visible = false;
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
