using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;

public class CryptexManager_SC : MonoBehaviour
{
    [SerializeField] private List<GameObject> cryptexRows;

    [ShowInInspector, DictionaryDrawerSettings(KeyLabel = "RowID", ValueLabel = "RowFaceValue")]
    private Dictionary<string, GameObject> cryptexWinningFaces = new Dictionary<string, GameObject>() { {"DefaultID", null} };
    
    
    private void Awake()
    {
        GetRows();
    }

    private void GetRows()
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
    private void GetWinningFaces()
    {
        cryptexWinningFaces.Clear();
        foreach (var cryptexRow in cryptexRows)
        {
            CryptexRowManager_SC tempRow = cryptexRow.GetComponent<CryptexRowManager_SC>();
            cryptexWinningFaces.Add(tempRow.cryptexRow.cryptexRowID, tempRow.CalculateFaceResult());
        }
    }
}
