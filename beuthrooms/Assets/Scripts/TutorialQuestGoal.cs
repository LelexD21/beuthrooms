using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class TutorialQuestGoal
{
    public TutorialGoalType goalType;
    public bool goalReached = false;
    public bool isReached() 
    {
        return goalReached;
    }

    public void WASD_Controls() 
    {
        if (goalType == TutorialGoalType.Controls)
        {
            if (Input.GetKey(KeyCode.W))
            {
                goalReached = true;
            }
        }
    }
}

public enum TutorialGoalType
{
    Controls,
    Flashlight,
    Items,
    Inventory,
    Note,
    Key
}