using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Sirenix.OdinInspector;
using Sirenix.Utilities;

public class CryptexManager_SC : MonoBehaviour
{
    public List<CryptexRow_SC> cryptexRows;
    
    public List<GameObject> activeFaces;
    

    private void Awake()
    {
        GetRowsAndSlots();
    }

    [Button(ButtonSizes.Large)]
    private void AddNewFace()
    {
        //cryptexRow.cryptexFace.Add(new CryptexRow_SC.CryptexFace {faceID = cryptexRow.cryptexFace.Count + 1, faceType = CryptexRow_SC.CryptexFace.FaceType.Agility});
    }
    
    // crée un nouvel objet "CryptexRow_SC" par gameObject "CryptexRows" enfant du préfab "Cryptex"
    // récupère ensuite les gameObject "slots" pour les ajouter à la liste "CryptexRow_SC.cryptexSlots" du nouvel objet crée (/!\ dépend de la position des enfants de l'objet)
    private void GetRowsAndSlots()
    {
        for (int i = 0; i < gameObject.transform.childCount; i++)
        {
            CryptexRow_SC cryptexRow = new CryptexRow_SC{cryptexRowID = "Cryptex_" + i, cryptexRowGO = gameObject.transform.GetChild(i).gameObject};
            for (int j = 0; j < cryptexRow.cryptexRowGO.transform.GetChild(0).childCount; j++)
            {
                cryptexRow.cryptexSlots.Add(cryptexRow.cryptexRowGO.transform.GetChild(0).GetChild(j).gameObject);
            }
            cryptexRows.Add(cryptexRow);
        }
    }
    
    //retourne l'index de la face supérieur des cercles de cryptex
    [Button(ButtonSizes.Large)]
    private void FindFaceResults()
    {
        foreach (CryptexRow_SC cryptexRow in cryptexRows)
        {
            Debug.Log("Cryptex row " + cryptexRow.cryptexRowID + " result is " + cryptexRow.cryptexSlots[CalculateFaceResult(cryptexRow)]);
        }
    }
    
    private int CalculateFaceResult(CryptexRow_SC cryptexRow)
    {
        int maxIndex = 0;
        for (int i = 0; i < cryptexRow.cryptexSlots.Count; i++)
        {
            if (cryptexRow.cryptexSlots[maxIndex].transform.position.y < cryptexRow.cryptexSlots[i].transform.position.y)
            {
                maxIndex = i;
            }
        }
        
        return maxIndex;
    }

    [Button(ButtonSizes.Large)]
    public void SetDefaultActiveFaces()
    {
        activeFaces.Clear();
        List<GameObject> rowOrdered = cryptexRows[0].cryptexSlots.OrderByDescending(obj => obj.transform.position.y).Take(5).ToList();
        activeFaces = rowOrdered.ToList();

        foreach (GameObject slot in activeFaces)
        {
            slot.GetComponent<CryptexActiveFaceDetection_SC>().isActive = true;
        }
    }
    public void SlotMoved(GameObject slot, bool movedIn)
    {
        if (movedIn)
        {
            activeFaces.Add(slot);
        }
        else
        {
            activeFaces.Remove(slot);
        }
    }
}
