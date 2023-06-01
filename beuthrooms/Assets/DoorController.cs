using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorController : MonoBehaviour
{
    private Animator doorAnimator;

    private void Start()
    {
        doorAnimator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            OpenDoor();
        }
        else if (Input.GetKeyDown(KeyCode.C))
        {
            CloseDoor();
        }
    }

    private void OpenDoor()
    {
        doorAnimator.SetTrigger("TriOpen");
    }

    private void CloseDoor()
    {
        doorAnimator.SetTrigger("TriClose");
    }
}