using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using DG.Tweening;

public class CryptexManager_SC : MonoBehaviour
{
    #region Variables

    private Character_SC character;
    
    [Header("CryptexRowsManagment")]
    public GameObject undefinedCryptexRow;
    public CryptexRowManager_SC newCryptexRowManager;
    [SerializeField] private List<CryptexRowManager_SC> cryptexRows;
    private int spaceBetweenRows;

    [Header("RotationParameters")]
    public int minRowTurns = 3;
    public int maxRowTurns = 10;
    public float minTurnDuration = 2f;
    public float maxTurnDuration = 6f;
    public AnimationCurve accelerationCurve;
    
    [Header("CryptexFacesSprites")]
    public Sprite agilityFaceSprite;
    public Sprite constitutionFaceSprite;
    public Sprite knowledgeFaceSprite;
    public Sprite perceptionFaceSprite;
    public Sprite strenghFaceSprite;
    public Sprite willpowerFaceSprite;
    
    [Header("FacesResults")]
    [ShowInInspector, DictionaryDrawerSettings(KeyLabel = "RowID", ValueLabel = "RowFaceValue")]
    private Dictionary<string, GameObject> cryptexWinningFaces = new Dictionary<string, GameObject>() { {"DefaultID", null} };

    #endregion
    
    private void Awake()
    {
        Setup();
    }

    [Button(ButtonSizes.Large)]
    private void Setup()
    {
        character = GetComponentInParent<Character_SC>();
        GenerateRowObjects();
        //GetRows();
    }

    // Générère autant d'objet "CryptexRowManager_SC" qu'il y a de "CryptexRow_SC" dans la fiche de personnage et détruit les anciens
    private void GenerateRowObjects()
    {
        cryptexRows.Clear();
        spaceBetweenRows = 0;
        foreach (var cryptexRow in character.characterCryptexRows)
        {
            newCryptexRowManager = null;
            newCryptexRowManager = Instantiate(undefinedCryptexRow.GetComponent<CryptexRowManager_SC>(), transform);
            newCryptexRowManager.cryptexRow = new CryptexRow_SC(cryptexRow); //crée un nouveau cryptexRow identique à celui de la fiche de perso, sans pour autant lui être relié (évite les problèmes en cas de destruction de l'objet)
            newCryptexRowManager.name = cryptexRow.cryptexRowID;
            cryptexRows.Add(newCryptexRowManager);
            
            //Incrémentation de la position du row
            Vector3 newPosition = new Vector3(transform.position.x + spaceBetweenRows, transform.position.y, transform.position.z);
            newCryptexRowManager.transform.localPosition = newPosition;
            spaceBetweenRows += 7;
            
            newCryptexRowManager.Setup();
        }
    }

    [Button(ButtonSizes.Large)]
    // Actualise les valeurs des rows déjà généré pour qu'ils correspondent aux valeurs de la fiche de personnage
    private void UpdateCryptexRows()
    {
        foreach (var cryptexRow in cryptexRows)
        {
            CryptexRow_SC tempRow = character.characterCryptexRows.Find((x) => x.cryptexRowID == cryptexRow.cryptexRow.cryptexRowID);
            cryptexRow.cryptexRow = new CryptexRow_SC(tempRow);
            cryptexRow.gameObject.name = tempRow.cryptexRowID;
            cryptexRow.Setup();
        }
    }

    [Button(ButtonSizes.Large)]
    private void GetWinningFaces() // Récupère les faces supérieures gagnantes de toutes les colonnes du cryptex
    {
        cryptexWinningFaces.Clear();
        foreach (var cryptexRow in cryptexRows)
        {
            CryptexRowManager_SC tempRow = cryptexRow.GetComponent<CryptexRowManager_SC>();
            cryptexWinningFaces.Add(tempRow.cryptexRow.cryptexRowID, tempRow.CalculateFaceResult());
        }

        foreach (var cryptexRow in cryptexWinningFaces)
        {
            Debug.Log("Wining face of " + cryptexRow.Key + " is " + cryptexRow.Value.GetComponent<CryptexSlot_SC>().face.faceType + ".");
        }
    }

    [Button(ButtonSizes.Large)]
    private void RotateRows()
    {
        foreach (var cryptexRow in cryptexRows)
        {
            Transform rowTransform = cryptexRow.transform;
            int rowTurns = Random.Range(minRowTurns, maxRowTurns);
            float duration = Random.Range(minTurnDuration, maxTurnDuration);
            int increment = Random.Range(0, 10);
            int totalRotation = (360 * rowTurns) + (increment * 36);
            
            Vector3 currentRotation = rowTransform.eulerAngles;
            Vector3 targetedRotation = new Vector3(currentRotation.x, 0, 0) + new Vector3(totalRotation, 0, 0);
            
            rowTransform.DOKill();
            
            rowTransform.DORotate(targetedRotation, duration, RotateMode.FastBeyond360).SetEase(accelerationCurve);
        }
    }
}
