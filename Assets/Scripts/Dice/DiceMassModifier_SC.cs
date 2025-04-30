using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class DiceMassModifier_SC : MonoBehaviour
{
    public List<Rigidbody> rbList;
    public Vector3 centerOfMass;
    public Vector3 defaultCenter;

    private void Awake()
    {
        defaultCenter = Vector3.zero;
    }

    [Button(ButtonSizes.Large)]
    private void ChangeCenterOfMass()
    {
        foreach (Rigidbody rb in rbList)
        {
            rb.centerOfMass = centerOfMass;
        }
    }
    
    [Button(ButtonSizes.Large)]
    private void ResetCenterOfMass()
    {
        foreach (Rigidbody rb in rbList)
        {
            rb.centerOfMass = defaultCenter;
        }
    }
}
