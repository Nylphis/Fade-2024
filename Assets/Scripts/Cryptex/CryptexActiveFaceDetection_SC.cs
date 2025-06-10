using System;
using UnityEngine;

public class CryptexActiveFaceDetection_SC : MonoBehaviour
{
    private CryptexManager_SC cryptexManager;
    [SerializeField] private bool isActive;

    private void Awake()
    {
        cryptexManager = gameObject.GetComponentInParent<CryptexManager_SC>();
    }

    /*
    private void OnTriggerEnter(Collider other)
    {
        if (isActive)
        {
            isActive = false;
        }
        else
        {
            isActive = true;
        }
        cryptexManager.SlotMoved(gameObject, isActive);
    }
    */
}
