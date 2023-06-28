using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorinteractScript : MonoBehaviour
{
    public float interactDistance = 10f;
    private AudioManager audioManager;
    // Start is called before the first frame update
    void Start()
    {
        audioManager = FindObjectOfType<AudioManager>();
        Debug.Log("DoorInteractScript.cs - Start");
    }

    // Update is called once per frame
    void Update()
    
    {

        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("DoorInteractScript.cs - (Input.GetKeyDown(KeyCode.E)");
            Ray ray = new Ray(transform.position, transform.forward);
            RaycastHit hit;
            if(Physics.Raycast(ray, out hit, interactDistance)){
                if(hit.collider.CompareTag("Door"))
                {
                    DoorScript doorScript = hit.collider.transform.GetComponent<DoorScript>();
                    if(doorScript == null) return;
                    if(KeyInventory.keys[doorScript.index] == true)
                    {
                        doorScript.ChangeDoorState();
                        if (doorScript.open)
                        {
                            audioManager.PlayDoorOpenSound();
                        }
                        else
                        {
                            audioManager.PlayDoorClosedSound();
                        }
                    }
                }
                else if(hit.collider.CompareTag("Key"))
                {
                    KeyInventory.keys[hit.collider.GetComponent<Key>().index] = true;
                    Destroy(hit.collider.gameObject);
                }
               
            }
        }
    }
}
