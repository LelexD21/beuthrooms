using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "InteractionObject", menuName = "InteractionObject/Create New Object")]
public class InteractionObject : ScriptableObject {
    
    public int id;
    public string ObjName;
    public int value;
    public Sprite icon;
}
