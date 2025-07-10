using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Sirenix.OdinInspector;

public class CryptexRowManager_SC : MonoBehaviour
{
    public CryptexRow_SC cryptexRow;
    public List<GameObject> activeSlots;
    public List<GameObject> unactiveSlots;
    public GameObject firstActiveSlot;
    public int firstSlotIndex;
    public GameObject upperSlot;
    private int count;
    
    public CryptexSlot_SC testedSlot;
    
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
        UpdateVisibleFaces();
        SetupSlotsFaces();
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
        UpdateSlotsFaces();
    }

    private void UpdateVisibleFaces()
    {
        // 1. Trier tous les slots par leur hauteur Y
        List<GameObject> slotsOrderedByY = new List<GameObject>(cryptexRow.cryptexSlots);
        slotsOrderedByY.Sort((a, b) => b.transform.position.y.CompareTo(a.transform.position.y));

        // 2. Sélectionner les slots actifs (ceux visibles au-dessus) et ceux inactifs (ceux invisible)
        count = Mathf.Min(topSlotNumber, slotsOrderedByY.Count);
        activeSlots = slotsOrderedByY.GetRange(0, count);
        unactiveSlots = slotsOrderedByY.Skip(count).ToList();
        
        // 3. Trier les slots actifs par leur profondeur Z
        activeSlots.Sort((a, b) => b.transform.position.z.CompareTo(a.transform.position.z));

        // 4. Trouver l’index du slot le plus haut en Z et stocker son index
        firstActiveSlot = activeSlots[0];
        firstSlotIndex = cryptexRow.cryptexSlots.IndexOf(firstActiveSlot);
        
        // 5. Désactiver les slots invisible
        foreach (GameObject slot in unactiveSlots)
        {
            slot.GetComponent<CryptexSlot_SC>().isActive = false;
        }
    }

    private void UpdateSlotsFaces()
    {
        for (int i = 0; i < activeSlots.Count; i++)
        {
            testedSlot = activeSlots[i].GetComponent<CryptexSlot_SC>();
            
            if (!testedSlot.isActive)
            {
                if (activeSlots.IndexOf(testedSlot.gameObject) == 0)
                {
                    CryptexSlot_SC nextSlot = activeSlots[1].GetComponent<CryptexSlot_SC>();
                    
                    if (nextSlot.face.faceID == 0)
                    {
                        testedSlot.face = cryptexRow.cryptexFace[cryptexRow.cryptexFace.Count - 1]; // [^1] équivaudrait à prendre le dernier éléments de la liste
                        testedSlot.isActive = true;
                        nextSlot = null;
                    }
                    else
                    {
                        int slotIndex = nextSlot.face.faceID - 1;
                        testedSlot.face = cryptexRow.cryptexFace[slotIndex];
                        testedSlot.isActive = true;
                        nextSlot = null;
                    }
                }
                
                else if (activeSlots.IndexOf(testedSlot.gameObject) == count -1)
                {
                    int index = activeSlots.IndexOf(testedSlot.gameObject);
                    CryptexSlot_SC previousSlot = activeSlots[index-1].GetComponent<CryptexSlot_SC>();
                    
                    if (previousSlot.face.faceID == cryptexRow.cryptexFace.Count - 1)
                    {
                        int slotIndex = 0 % cryptexRow.cryptexFace.Count;
                        testedSlot.face = cryptexRow.cryptexFace[slotIndex];
                        testedSlot.isActive = true;
                    }
                    else
                    {
                        int slotIndex = previousSlot.face.faceID + 1 % cryptexRow.cryptexFace.Count;
                        testedSlot.face = cryptexRow.cryptexFace[slotIndex];
                        testedSlot.isActive = true;
                    }
                }
                Debug.Log(activeSlots.IndexOf(testedSlot.gameObject));
                Debug.Log(testedSlot);
            }
        }
    }

    private void SetupSlotsFaces()
    {
        // Assigner les faces cycliquement depuis le début de la liste cryptexFace, seulement aux éléments non actifs
        for (int i = 0; i < activeSlots.Count; i++)
        {
            GameObject slot = activeSlots[i];
            CryptexSlot_SC slotSC = slot.GetComponent<CryptexSlot_SC>();

            int slotIndex = i % cryptexRow.cryptexFace.Count;
            slotSC.face = cryptexRow.cryptexFace[slotIndex];
            slotSC.isActive = true;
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
    public GameObject CalculateFaceResult()
    {
        List<GameObject> slotsOrderedByY = new List<GameObject>(cryptexRow.cryptexSlots);
        slotsOrderedByY.Sort((a, b) => b.transform.position.y.CompareTo(a.transform.position.y));
        upperSlot = slotsOrderedByY[0];
        
        Debug.Log("Cryptex row " + cryptexRow.cryptexRowID + " result is " + upperSlot.GetComponent<CryptexSlot_SC>().face.faceType);
        return upperSlot;
    }
}
