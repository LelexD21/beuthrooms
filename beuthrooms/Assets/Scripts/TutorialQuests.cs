using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class TutorialQuests
{
    public string title;

    public bool isActive;

    public TutorialQuestGoal goal;

    public void Complete()
    {
        isActive = false;
        Debug.Log(title + " completed!");
    }
}
