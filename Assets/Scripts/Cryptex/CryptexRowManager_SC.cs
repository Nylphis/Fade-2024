using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Sirenix.OdinInspector;

public class CryptexRowManager_SC : MonoBehaviour
{
    public CryptexRow_SC cryptexRow;
    public List<GameObject> activeSlots;
    private int topSlotNumber = 5;
    
    private void Awake()
    {
        Setup();
    }

    #region Setup

    private void Setup()
    {
        InitialiseRow();
        GetAllSlots();
    }
    private void InitialiseRow()
    {
        cryptexRow = new CryptexRow_SC{cryptexRowID = gameObject.name, cryptexRowGO = gameObject};
    }

    // récupère les gameObject "slots" pour les ajouter à la liste "CryptexRow_SC.cryptexSlots" (/!\ dépend de la position des enfants de l'objet)
    private void GetAllSlots()
    {
        for (int j = 0; j < cryptexRow.cryptexRowGO.transform.GetChild(0).childCount; j++)
        {
            cryptexRow.cryptexSlots.Add(cryptexRow.cryptexRowGO.transform.GetChild(0).GetChild(j).gameObject);
        }
    }

    #endregion

    private void Update()
    {
        UpdateVisibleFaces();
    }

    private void UpdateVisibleFaces()
    {
        /*
        // 1. Trier les slots par leur hauteur (Y)
        List<GameObject> slotsOrdered = new List<GameObject>(cryptexRow.cryptexSlots);
        slotsOrdered.Sort((a, b) => b.transform.position.y.CompareTo(a.transform.position.y));

        // 2. Sélectionner les 5 slots les plus hauts
        int count = Mathf.Min(topSlotNumber, slotsOrdered.Count);
        activeSlots = slotsOrdered.GetRange(0, count);
        
        // 3. Réassigner les faces cycliquement depuis le début de la liste cryptexFace
        for (int i = 0; i < activeSlots.Count; i++)
        {
            GameObject slot = activeSlots[i];
            CryptexSlot_SC slotSC = slot.GetComponent<CryptexSlot_SC>();

            int dataIndex = i % cryptexRow.cryptexFace.Count;
            slotSC.face = cryptexRow.cryptexFace[dataIndex];
            slotSC.isActive = true;
        }

        // Désactiver les autres slots
        foreach (GameObject slot in cryptexRow.cryptexSlots)
        {
            if (!activeSlots.Contains(slot))
            {
                CryptexSlot_SC slotSC = slot.GetComponent<CryptexSlot_SC>();
                slotSC.isActive = false;
            }
        }
        */
        
        // 1. Trier tous les slots par leur hauteur Y (du plus haut au plus bas)
        List<GameObject> slotsOrderedByY = new List<GameObject>(cryptexRow.cryptexSlots);
        slotsOrderedByY.Sort((a, b) => b.transform.position.y.CompareTo(a.transform.position.y));

        // 2. Sélectionner les slots actifs (ceux visibles au-dessus)
        int count = Mathf.Min(topSlotNumber, slotsOrderedByY.Count);
        activeSlots = slotsOrderedByY.GetRange(0, count);

        // 3. Trouver l’index du slot le plus haut dans la liste physique
        GameObject topSlot = activeSlots[0];
        int topSlotIndex = cryptexRow.cryptexSlots.IndexOf(topSlot);

        // 4. Créer la liste des faces décalées en partant de topSlotIndex
        List<CryptexRow_SC.CryptexFace> rotatedFaces = new List<CryptexRow_SC.CryptexFace>();
        int totalFaces = cryptexRow.cryptexFace.Count;

        for (int i = 0; i < activeSlots.Count; i++)
        {
            int dataIndex = (topSlotIndex + i) % totalFaces;
            rotatedFaces.Add(cryptexRow.cryptexFace[dataIndex]);
        }

        // 5. Affecter les faces seulement aux slots actifs
        for (int i = 0; i < activeSlots.Count; i++)
        {
            GameObject slot = activeSlots[i];
            CryptexSlot_SC slotSC = slot.GetComponent<CryptexSlot_SC>();
            slotSC.face = rotatedFaces[i];
            slotSC.isActive = true;
        }

        // 6. Désactiver tous les autres slots
        foreach (GameObject slot in cryptexRow.cryptexSlots)
        {
            if (!activeSlots.Contains(slot))
            {
                CryptexSlot_SC slotSC = slot.GetComponent<CryptexSlot_SC>();
                slotSC.isActive = false;
                slotSC.face = null; // Optionnel : vider la face si nécessaire
            }
        }
        
    }

    //crée un row fonctionnel (cette étape peut être sautée, mais il faudra alors setup le row à la main dans l'éditeur
    [Button(ButtonSizes.Large)]
    private void AddNewFace()
    {
        cryptexRow.cryptexFace.Add(new CryptexRow_SC.CryptexFace {faceID = cryptexRow.cryptexFace.Count + 1, faceType = CryptexRow_SC.CryptexFace.FaceType.Agility});
    }
    
    //retourne l'index de la face supérieur des cercles de cryptex
    [Button(ButtonSizes.Large)]
    public int CalculateFaceResult()
    {
        int maxIndex = 0;
        for (int i = 0; i < cryptexRow.cryptexSlots.Count; i++)
        {
            if (cryptexRow.cryptexSlots[maxIndex].transform.position.y < cryptexRow.cryptexSlots[i].transform.position.y)
            {
                maxIndex = i;
            }
        }
        //Debug.Log("Cryptex row " + cryptexRow.cryptexRowID + " result is " + maxIndex);
        return maxIndex;
    }
    
    public void SlotMoved(GameObject slot, bool movedIn)
    {
        /*
        if (movedIn)
        {
            activeFaces.Add(slot);
        }
        else
        {
            activeFaces.Remove(slot);
        }
        */
    }
}
