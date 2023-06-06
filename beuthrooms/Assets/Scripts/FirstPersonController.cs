using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FirstPersonController : MonoBehaviour 
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2.0f;
    [SerializeField] private float sprintSpeed = 8.0f;
    [SerializeField] private float normalSprintSpeed = 8.0f;
    [SerializeField] private float sneakSpeed = 0.5f;
    [SerializeField] private float stamina = 5.0f;
    [SerializeField] private float maxStamina = 5.0f;
    [SerializeField] private CharacterController controller;
    
    [Header("Keybinds")]
    [SerializeField] private KeyCode sprintKey = KeyCode.LeftShift;
    [SerializeField] private KeyCode sneakKey = KeyCode.LeftControl;
    [SerializeField] private KeyCode invKey = KeyCode.I;
    [SerializeField] private KeyCode interactionKey = KeyCode.E;

    [Header("Camera")]
    [SerializeField] private GameObject CinemachineCameraTarget;
 
    [Header("Ground Check")] 
    [SerializeField] private Rigidbody rb;
    [SerializeField] LayerMask whatIsGround;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundDistance = 0.4f;
    [SerializeField] private float gravity = -9.81f;
    private float horiInput;
    private float vertInput;
    private bool isGrounded = true;
    private Vector3 velocity;

    [Header("sneakCamera")]
    public float crouchYScale = 0.5f;
    public float startYScale;

    [Header("Inventory")]
    [SerializeField] private GameObject inv;
    private bool invOpen = false;
    
    [Header("Sound")]
    public bool isMoving;
    public AudioManager audioManager;

     [Header("UI")]
    public BarManager barManager;
     [SerializeField] private float staminaDecreaseRate = 0.1f;
    private bool isSprinting = false;

    [Header("sonstiges")]
    private Collectible currentCollectible;
    private ItemPickUp currentPickUp;


    [SerializeField] private TutorialQuests tutorialQuest;
    private void Awake()
    {
        if (CinemachineCameraTarget == null)
        {
            CinemachineCameraTarget = GameObject.FindGameObjectWithTag("MainCamera");
        }
    }

    private void Start() 
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        //sneak
        startYScale = transform.localScale.y;

        //sound
        audioManager = GameObject.FindGameObjectWithTag("SoundController").GetComponent<AudioManager>();

    }

    private void Update()
    {
        GroundCheck();
        Movement();

        if(Input.GetKeyUp(invKey)) 
        {
            invOpen = !invOpen;
            inv.SetActive(invOpen);
        }
        TutorialQuest();

    isMoving = (horiInput != 0 || vertInput != 0);

    if (isMoving)
    {
        if (Input.GetKey(sprintKey))
        {
            audioManager.PlayFootstepSoundFaster();
        }
        else
        {
            audioManager.PlayFootstepSound();
        }

        if (Input.GetKeyDown(interactionKey))
        {
            if (currentCollectible != null)
            {
                currentCollectible.OnCollectKeyPressed();
                currentCollectible = null;
            }
            if (currentPickUp != null)
            {
                 currentPickUp.OnCollectKeyPressed();
                currentPickUp = null;
            }
        }
    }
    else
    {
        audioManager.StopFootstepSound();
    }

    if (Input.GetKey(sneakKey))
    {
        audioManager.StopFootstepSound();
    }
}

    private void FixedUpdate()
    {
        
    }

    private void LateUpdate()
    {
        
    }

    private void GroundCheck()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, whatIsGround);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2.0f;
        }
    }

    private void Movement()
    {
        horiInput = Input.GetAxis("Horizontal");
        vertInput = Input.GetAxis("Vertical");

        Vector3 move = transform.right * horiInput + transform.forward * vertInput;
        //sneak
        transform.localScale= new Vector3(transform.localScale.x , startYScale , transform.localScale.z);
        
        if (Input.GetKey(sprintKey))
        {
            stamina = Mathf.Clamp(stamina - (1.0f * Time.deltaTime), 0.0f, maxStamina);

            if (stamina > 0.0f)
            {
                controller.Move(move * sprintSpeed * Time.deltaTime);
            }
            else
            {
                controller.Move(move * moveSpeed * Time.deltaTime);
                
            }

            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);

            // Stamina in der UI aktualisieren
            barManager.LoseStamina(1.0f * Time.deltaTime);
        }
        else if (Input.GetKey(sneakKey))
        {
            controller.Move(move * sneakSpeed * Time.deltaTime);
            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);      
            //sneak
            transform.localScale= new Vector3(transform.localScale.x , crouchYScale , transform.localScale.z);
            rb.AddForce(Vector3.down * 5f, ForceMode.Impulse);
            barManager.LoseStamina(0.0f * Time.deltaTime);
        }
        else
        {
            stamina = Mathf.Clamp(stamina + (3.0f * Time.deltaTime), 0.0f, maxStamina);

            if (stamina == maxStamina)
            {
                sprintSpeed = normalSprintSpeed;
            }

            controller.Move(move * moveSpeed * Time.deltaTime);
            
            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);

            // Stamina in der UI aktualisieren
            barManager.FillStamina(3.0f * Time.deltaTime);

            // Stamina-Wert begrenzen
            stamina = Mathf.Clamp(stamina, 0.0f, maxStamina);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        Collectible collectible = other.GetComponent<Collectible>();
        if (collectible != null)
        {
            currentCollectible = collectible;
        }

        ItemPickUp pickups = other.GetComponent<ItemPickUp>();
        if (pickups != null)
        {
            currentPickUp = pickups;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Collectible collectible = other.GetComponent<Collectible>();
        if (collectible != null && collectible == currentCollectible)
        {
            currentCollectible = null;
        }
         ItemPickUp pickups = other.GetComponent<ItemPickUp>();
        if (pickups != null && pickups == currentPickUp)
        {
            currentPickUp = null;
        }
    }
    private void Interaction() {
        
    }

    private void TutorialQuest()
    {
        if (tutorialQuest.isActive)
        {
            tutorialQuest.goal.WASD_Controls();
            if (tutorialQuest.goal.isReached())
            {
                tutorialQuest.Complete();
            }
        }
    }
    public void IncreaseStamina(int value){
        stamina+= value;
        barManager.FillStamina(10.0f * Time.deltaTime);
    }
    public void IncreaseHealth(int value){
        //hp  +=value;
    }
}
