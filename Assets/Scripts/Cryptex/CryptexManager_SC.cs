using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using DG.Tweening;

public class CryptexManager_SC : MonoBehaviour
{
    #region Variables

    public Sprite agilityFaceSprite;
    public Sprite constitutionFaceSprite;
    public Sprite knowledgeFaceSprite;
    public Sprite perceptionFaceSprite;
    public Sprite strenghFaceSprite;
    public Sprite willpowerFaceSprite;
    
    [SerializeField] private List<GameObject> cryptexRows;

    [ShowInInspector, DictionaryDrawerSettings(KeyLabel = "RowID", ValueLabel = "RowFaceValue")]
    private Dictionary<string, GameObject> cryptexWinningFaces = new Dictionary<string, GameObject>() { {"DefaultID", null} };

    public int minRowTurns = 3;
    public int maxRowTurns = 10;
    public float minTurnDuration = 2f;
    public float maxTurnDuration = 6f;

    public AnimationCurve accelerationCurve;

    #endregion
    
    private void Awake()
    {
        Setup();
    }

    private void Setup()
    {
        GetRows();
    }

    private void GetRows() // Récupère les colonnes en enfant du cryptex
    {
        cryptexRows.Clear();
        if (gameObject.transform.childCount > 0)
        {
            for (int i = 0; i < gameObject.transform.childCount; i++)
            {
                cryptexRows.Add(transform.GetChild(i).gameObject);
            }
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
