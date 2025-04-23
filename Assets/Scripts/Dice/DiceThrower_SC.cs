using System;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

public class DiceThrower_SC : MonoBehaviour
{
    #region Variables
    
    public int throwForce = 25;
    public int throwTorque = 50;
    public float maxVelocity = 1000f;
    
    private Rigidbody rb;

    #endregion

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (CheckIfObjectStopped() == true)
        {
            
        }
    }

    private bool CheckIfObjectStopped()
    {
        if (rb.linearVelocity == Vector3.zero && rb.angularVelocity == Vector3.zero)
        {
            return true;
        }
        return false;
    }

    private void FindFaceResult()
    {
        
    } 

    [Button(ButtonSizes.Large)]
    private void ThrowDice()
    {
        SetInitialState();
    }
    private void SetInitialState()
    {
        float x = Random.Range(1, 360);
        float y = Random.Range(1, 360);
        float z = Random.Range(1, 360);
        Quaternion rotation = Quaternion.Euler(x, y, z);
        
        x = Random.Range(throwForce * 0.8f, throwForce);
        y = Random.Range(throwForce * 0.8f, throwForce);
        z = Random.Range(throwForce * 0.8f, throwForce);
        Vector3 force = new Vector3(x, y, z);
        
        x = Random.Range(throwTorque * 0.8f, throwTorque);
        y = Random.Range(throwTorque * 0.8f, throwTorque);
        z = Random.Range(throwTorque * 0.8f, throwTorque);
        Vector3 torque = new Vector3(x, y, z);
        
        rb.maxAngularVelocity = maxVelocity;
        rb.AddTorque(torque, ForceMode.VelocityChange);
    }
}
