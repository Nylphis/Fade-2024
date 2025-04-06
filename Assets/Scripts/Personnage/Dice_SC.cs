using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Rendering;

[System.Serializable]
public class Dice_SC
{
    public string diceID;
    private const int faceNumber = 6;
    [ListDrawerSettings(IsReadOnly = false, DraggableItems = false, ShowPaging = false, NumberOfItemsPerPage = 6, HideAddButton = true, HideRemoveButton = true)]
    public DiceFace[] diceFaces = new DiceFace[faceNumber];
    public Dice_SC()
    {
        DiceFace.FaceType[] faceTypes = (DiceFace.FaceType[])Enum.GetValues(typeof(DiceFace.FaceType));
        
        for (int i = 0; i < faceNumber; i++)
        {
            diceFaces[i] = new DiceFace
            {
                faceID = i +1,
                faceType = faceTypes[i % faceTypes.Length]
            };
        }
    }
    
    [System.Serializable]
    public class DiceFace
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

        [ReadOnly] public int faceID;
        public FaceType faceType;
    }
}