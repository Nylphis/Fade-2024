using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Sirenix.OdinInspector;

public class CryptexRowManager_SC : MonoBehaviour
{
    #region Variables

    public CryptexRow_SC cryptexRow;
    public List<GameObject> activeSlots;
    public List<GameObject> unactiveSlots;
    
    public GameObject upperSlot;
    
    private CryptexManager_SC cryptexManager;
    private GameObject firstActiveSlot;
    private int firstSlotIndex;
    private CryptexSlot_SC testedSlot;
    private int topSlotNumber = 5;
    private int maxActiveNumber;
    
    #endregion
    
    private void Awake()
    {
        Setup();
    }

    #region Setup

    private void Setup()
    {
        cryptexManager = gameObject.GetComponentInParent<CryptexManager_SC>();
        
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
    
    // Gestion de la visibilité des faces et de leur valeur
    #region DynamicFaceManagment
    private void UpdateVisibleFaces()
    {
        // 1. Trier tous les slots par leur hauteur Y
        List<GameObject> slotsOrderedByY = new List<GameObject>(cryptexRow.cryptexSlots);
        slotsOrderedByY.Sort((a, b) => b.transform.position.y.CompareTo(a.transform.position.y));
        

        // 2. Sélectionner les slots actifs (ceux visibles au-dessus) et ceux inactifs (ceux invisible)
        maxActiveNumber = Mathf.Min(topSlotNumber, slotsOrderedByY.Count);
        activeSlots = slotsOrderedByY.GetRange(0, maxActiveNumber);
        unactiveSlots = slotsOrderedByY.Skip(maxActiveNumber).ToList();
        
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
        for (int i = 0; i < activeSlots.Count; i++) // Pour tous les objets de activeSlots
        {
            testedSlot = activeSlots[i].GetComponent<CryptexSlot_SC>();
            
            // Si le slot actuellement testé n'est pas actif j'éxectute le code, sinon c'est qu'il a déjà été géré ultérieurement (soit en setup, soit dans une autre instance de cette boucle)
            if (!testedSlot.isActive)
            {
                // Si le slot testé est en première position dans la liste = qu'il arrive du haut en Z (puisque la liste se trie de haut en bas)
                if (activeSlots.IndexOf(testedSlot.gameObject) == 0)
                {
                    CryptexSlot_SC nextSlot = activeSlots[1].GetComponent<CryptexSlot_SC>();
                    
                    // Si la valeur d'ID du slot d'après (donc plus bas en Z, donc arrivé avant dans le sens de rotation) est de 0, on boucle pour éviter les erreurs d'index
                    if (nextSlot.face.faceID == 0)
                    {
                        testedSlot.face = cryptexRow.cryptexFace[cryptexRow.cryptexFace.Count - 1]; // [^1] équivaudrait à prendre le dernier éléments de la liste
                        testedSlot.isActive = true;
                        LoadFaceSprite(testedSlot);
                    }
                    // Si ce n'est pas le cas, on retire prend juste la valeur d'ID du slot d'après à laquelle on retire 1
                    else
                    {
                        testedSlot.face = cryptexRow.cryptexFace[nextSlot.face.faceID - 1];
                        testedSlot.isActive = true;
                        LoadFaceSprite(testedSlot);
                    }
                }
                
                // Si le slot testé est en dernière position dans la liste = qu'il arrive du bas en Z
                else if (activeSlots.IndexOf(testedSlot.gameObject) == maxActiveNumber -1)
                {
                    int index = activeSlots.IndexOf(testedSlot.gameObject);
                    CryptexSlot_SC previousSlot = activeSlots[index-1].GetComponent<CryptexSlot_SC>();
                    
                    // Si la valeur d'ID du slot d'avant (donc plus haut en Z, donc arrivé avant dans le sens de rotation) est de la valeur max, on boucle pour éviter les erreurs d'index
                    if (previousSlot.face.faceID == cryptexRow.cryptexFace.Count - 1)
                    {
                        testedSlot.face = cryptexRow.cryptexFace[0];
                        testedSlot.isActive = true;
                        LoadFaceSprite(testedSlot);
                    }
                    // Si ce n'est pas le cas, on retire prend juste la valeur d'ID du slot d'avant à laquelle on ajoute 1
                    else
                    {
                        testedSlot.face = cryptexRow.cryptexFace[previousSlot.face.faceID + 1];
                        testedSlot.isActive = true;
                        LoadFaceSprite(testedSlot);
                    }
                }
                //Debug.Log(activeSlots.IndexOf(testedSlot.gameObject));
                //Debug.Log(testedSlot);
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
            LoadFaceSprite(slotSC);
        }
    }
    
    #endregion

    // Update les sprites en fonction du type de la face
    private void LoadFaceSprite(CryptexSlot_SC slot)
    {
        switch (slot.face.faceType)
        {
            case CryptexRow_SC.CryptexFace.FaceType.Agility:
            {
                slot.GetComponent<SpriteRenderer>().sprite = cryptexManager.agilityFaceSprite;
            }
            break;
            case CryptexRow_SC.CryptexFace.FaceType.Constitution:
            {
                slot.GetComponent<SpriteRenderer>().sprite = cryptexManager.constitutionFaceSprite;
            }
            break;
            case CryptexRow_SC.CryptexFace.FaceType.Knowledge:
            {
                slot.GetComponent<SpriteRenderer>().sprite = cryptexManager.knowledgeFaceSprite;
            }
            break;
            case CryptexRow_SC.CryptexFace.FaceType.Perception:
            {
                slot.GetComponent<SpriteRenderer>().sprite = cryptexManager.perceptionFaceSprite;
            }
            break;
            case CryptexRow_SC.CryptexFace.FaceType.Strengh:
            {
                slot.GetComponent<SpriteRenderer>().sprite = cryptexManager.strenghFaceSprite;
            }
            break;
            case CryptexRow_SC.CryptexFace.FaceType.Willpower:
            {
                slot.GetComponent<SpriteRenderer>().sprite = cryptexManager.willpowerFaceSprite;
            }
            break;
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
        
        //Debug.Log("Cryptex row " + cryptexRow.cryptexRowID + " result is " + upperSlot.GetComponent<CryptexSlot_SC>().face.faceType);
        return upperSlot;
    }
}
