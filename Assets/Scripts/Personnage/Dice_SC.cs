using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dice_SC
{
    public enum FaceType
    {
        Strengh,
        Agility,
        Constitution,
        Perception,
        Knowledge,
        Willpower
    }
    
    public Dictionary<int, FaceType> faces;
}