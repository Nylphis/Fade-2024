using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;


[Serializable]
public class CryptexRow_SC
{
    public string cryptexRowID;
    public GameObject cryptexRowGO;
    public List<GameObject> cryptexSlots = new List<GameObject>();
    private const int baseFaceNumber = 6;
    [ListDrawerSettings(IsReadOnly = false, DraggableItems = false, ShowPaging = false, NumberOfItemsPerPage = 6, HideAddButton = true, HideRemoveButton = true)]
    public List<CryptexFace> cryptexFace = new List<CryptexFace>();
    
    public CryptexRow_SC()
    {
        CryptexFace.FaceType[] faceTypes = (CryptexFace.FaceType[])Enum.GetValues(typeof(CryptexFace.FaceType));
        
        for (int i = 0; i < baseFaceNumber; i++)
        {
            cryptexFace.Add(new CryptexFace {faceID = i +1, faceType = faceTypes[i % faceTypes.Length]});
        }
    }
    
    [Serializable]
    public class CryptexFace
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