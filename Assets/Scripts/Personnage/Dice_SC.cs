using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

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
    
    public SerializedDictionary<int, FaceType> faces;
}