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
