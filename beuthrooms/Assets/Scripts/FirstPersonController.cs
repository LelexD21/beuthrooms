using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
    public AudioSource audioSource;
    public AudioClip schrittSound;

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
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = schrittSound;

    }

    private void Update()
    {
        GroundCheck();
        Movement();

        //audio
        if(Input.GetKeyUp(invKey)) {
            invOpen = !invOpen;
            inv.SetActive(invOpen);
        }

         {
        isMoving = (horiInput != 0 || vertInput != 0);
        
        
         if (isMoving && !audioSource.isPlaying)
        {
            audioSource.Play();
        }
         if (Input.GetKey(sneakKey))
        {
        isMoving = false; // Setze isMoving explizit auf false
        audioSource.Stop(); // Stoppe den Soundeffekt
        } else if (Input.GetKey(sprintKey))
        {
        audioSource.pitch = 1.5f; // Beispielwert, passe ihn nach Bedarf an
        }
        else
        {
        audioSource.pitch = 1.0f; // Standardpitch, wenn nicht gesprintet wird
        }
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
        }
        else if (Input.GetKey(sneakKey))
        {
            controller.Move(move * sneakSpeed * Time.deltaTime);
            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);      
            //sneak
            transform.localScale= new Vector3(transform.localScale.x , crouchYScale , transform.localScale.z);
            rb.AddForce(Vector3.down * 5f, ForceMode.Impulse);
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
        }
    }

    private void Interaction() {
        
    }
}
