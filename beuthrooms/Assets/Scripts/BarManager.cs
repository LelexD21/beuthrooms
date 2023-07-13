using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BarManager : MonoBehaviour
{
     [Header("Health")]
    public Image healthbar;
    public float healthamount = 0f;
    public float healthamountMAX = 0f;

     [Header("Stamina")]
    public Image staminaBar;
    public FirstPersonController fpController;
    public float staminaWert = 0f;
    public float maxStamina = 0f;
     [Header("Batterie")]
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
        //LEBEN
        healthamount = 200f;
        healthamountMAX = 200f;
        UpdateHealthBar(); 
        //Batterie 
        flashlight = FindObjectOfType<Flashlight>();
        batterieMaxWert = flashlight.batterieMax;
        //Stamina 
        fpController = FindObjectOfType<FirstPersonController>();
        maxStamina =  fpController.maxStamina;
        staminaWert = fpController.stamina;
        UpdateStaminaBar();
    }

    void Update()
    {

       //Stamina
        staminaWert = fpController.stamina;
        UpdateStaminaBar();
        //LEBEN
        UpdateHealthBar();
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
        Debug.Log("takedamage" + damage);
    }

    public void Heal(float healing){
        healthamount += healing;
        healthamount = Mathf.Clamp(healthamount, 0f, healthamountMAX);
        UpdateHealthBar();
    }
    public void UpdateStaminaBar()
    {
        float fillAmount = staminaWert / maxStamina;
        staminaBar.fillAmount = fillAmount;
    }
    public void UpdateHealthBar()
    {
        float fillAmount = healthamount / healthamountMAX;
        healthbar.fillAmount = fillAmount;
    }
}
