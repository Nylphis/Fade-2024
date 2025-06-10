using System;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using Sirenix.Utilities;

public class CryptexManager_SC : MonoBehaviour
{
    public List<CryptexRaw_SC> cryptexRaws;
    
    public List<GameObject> activeFaces;
    

    private void Awake()
    {
        GetRawsAndSlots();
    }

    [Button(ButtonSizes.Large)]
    private void AddNewFace()
    {
        //cryptexRaw.cryptexFace.Add(new CryptexRaw_SC.CryptexFace {faceID = cryptexRaw.cryptexFace.Count + 1, faceType = CryptexRaw_SC.CryptexFace.FaceType.Agility});
    }
    
    // crée un nouvel objet "CryptexRaw_SC" par gameObject "CryptexRaws" enfant du préfab "Cryptex"
    // récupère ensuite les gameObject "slots" pour les ajouter à la liste "CryptexRaw_SC.cryptexSlots" du nouvel objet crée (/!\ dépend de la position des enfants de l'objet)
    private void GetRawsAndSlots()
    {
        for (int i = 0; i < gameObject.transform.childCount; i++)
        {
            CryptexRaw_SC cryptexRaw = new CryptexRaw_SC{cryptexRawID = "Cryptex " + i, cryptexRawGO = gameObject.transform.GetChild(i).gameObject};
            for (int j = 0; j < cryptexRaw.cryptexRawGO.transform.GetChild(0).childCount; j++)
            {
                cryptexRaw.cryptexSlots.Add(cryptexRaw.cryptexRawGO.transform.GetChild(0).GetChild(j).gameObject);
            }
            cryptexRaws.Add(cryptexRaw);
        }
    }
    
    //retourne l'index de la face supérieur des cercles de cryptex
    [Button(ButtonSizes.Large)]
    private void FindFaceResults()
    {
        foreach (CryptexRaw_SC cryptexRaw in cryptexRaws)
        {
            Debug.Log("Cryptex raw " + cryptexRaw.cryptexRawID + " result is " + cryptexRaw.cryptexSlots[CalculateFaceResult(cryptexRaw)]);
        }
    }
    
    private int CalculateFaceResult(CryptexRaw_SC cryptexRaw)
    {
        int maxIndex = 0;
        for (int i = 0; i < cryptexRaw.cryptexSlots.Count; i++)
        {
            if (cryptexRaw.cryptexSlots[maxIndex].transform.position.y < cryptexRaw.cryptexSlots[i].transform.position.y)
            {
                maxIndex = i;
            }
        }
        
        return maxIndex;
    }

    /*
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
    */
}
