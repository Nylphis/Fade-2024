using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Sirenix.OdinInspector;

public class CryptexRowManager_SC : MonoBehaviour
{
    public CryptexRow_SC cryptexRow;
    public List<GameObject> activeFaces;
    
    private void Awake()
    {
        InitialiseRow();
        GetSlots();
        SetDefaultActiveFaces();
    }

    //crée un row fonctionnel (cette étape peut être sautée, mais il faudra alors setup le row à la main dans l'éditeur
    private void InitialiseRow()
    {
        cryptexRow = new CryptexRow_SC{cryptexRowID = gameObject.name, cryptexRowGO = gameObject};
    }

    // récupère les gameObject "slots" pour les ajouter à la liste "CryptexRow_SC.cryptexSlots" (/!\ dépend de la position des enfants de l'objet)
    private void GetSlots()
    {
        for (int j = 0; j < cryptexRow.cryptexRowGO.transform.GetChild(0).childCount; j++)
        {
            cryptexRow.cryptexSlots.Add(cryptexRow.cryptexRowGO.transform.GetChild(0).GetChild(j).gameObject);
        }
    }
    
    //détermine quelles sont les 5 slots les plus haut, et en fait les slots actifs par défaut
    [Button(ButtonSizes.Large)]
    public void SetDefaultActiveFaces()
    {
        activeFaces.Clear();
        List<GameObject> rowOrdered = cryptexRow.cryptexSlots.OrderByDescending(obj => obj.transform.position.y).Take(5).ToList();
        activeFaces = rowOrdered.ToList();

        foreach (GameObject slot in activeFaces)
        {
            slot.GetComponent<CryptexActiveFaceDetection_SC>().isActive = true;
        }
    }
    
    [Button(ButtonSizes.Large)]
    private void AddNewFace()
    {
        cryptexRow.cryptexFace.Add(new CryptexRow_SC.CryptexFace {faceID = cryptexRow.cryptexFace.Count + 1, faceType = CryptexRow_SC.CryptexFace.FaceType.Agility});
    }
    
    //retourne l'index de la face supérieur des cercles de cryptex
    [Button(ButtonSizes.Large)]
    private void FindFaceResults()
    {
        Debug.Log("Cryptex row " + cryptexRow.cryptexRowID + " result is " + cryptexRow.cryptexSlots[CalculateFaceResult()]);
    }
    
    private int CalculateFaceResult()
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
