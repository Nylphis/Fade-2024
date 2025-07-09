using UnityEngine;

public class CryptexSlot_SC : MonoBehaviour
{
    private CryptexRowManager_SC cryptexRowManager;
    public bool isActive;
    public CryptexRow_SC.CryptexFace face;

    private void Awake()
    {
        Setup();
    }

    private void Setup()
    {
        cryptexRowManager = gameObject.GetComponentInParent<CryptexRowManager_SC>();
    }

    /*
    #region TriggerDetection
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("InDetectionPlane") && isActive)
        {
            isActive = false;
        }
        else if (other.CompareTag("InDetectionPlane") && !isActive)
        {
            isActive = true;
            //faire avancer la liste de 1 et mettre la texture correspondante sur ce slot
        }
        else if (other.CompareTag("OutDetectionPlane") && isActive)
        {
            isActive = false;
        }
        else if (other.CompareTag("OutDetectionPlane") && !isActive)
        {
            isActive = true;
            //faire reculer la liste de 1 et mettre la texture correspondante sur ce slot
        }
        cryptexRowManager.SlotMoved(gameObject, isActive);
    }
    #endregion
    
    public void OnDrawGizmos()
    {
        float length = 10;
        Vector3 start = transform.position;
        Vector3 end = start + transform.up * length;
        Vector3 end2 = start + Vector3.up * length;
        Gizmos.color = Color.red;
        Gizmos.DrawLine(start, end);
        Gizmos.color = Color.green;
        Gizmos.DrawLine(start, end2);
    }
    */
    
}
