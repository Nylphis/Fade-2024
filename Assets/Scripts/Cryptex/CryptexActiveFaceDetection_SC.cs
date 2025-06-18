using System;
using UnityEngine;

public class CryptexActiveFaceDetection_SC : MonoBehaviour
{
    //private CryptexManager_SC cryptexManager;
    private CryptexRowManager_SC cryptexRowManager;
    public bool isActive;

    private void Awake()
    {
        //cryptexManager = gameObject.GetComponentInParent<CryptexManager_SC>();
        cryptexRowManager = gameObject.GetComponentInParent<CryptexRowManager_SC>();
    }
    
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
        //cryptexManager.SlotMoved(gameObject, isActive);
        cryptexRowManager.SlotMoved(gameObject, isActive);
    }
}
