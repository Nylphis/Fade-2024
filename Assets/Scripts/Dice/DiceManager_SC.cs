using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

public class DiceManager_SC : MonoBehaviour
{
    #region Variables
    
    public GameObject[] faceDetectors;
    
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
        if (CheckIfObjectStopped())
        {
            int indexResult = FindFaceResult();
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

    private int FindFaceResult()
    {
        int maxIndex = 0;
        for (int i = 0; i < faceDetectors.Length; i++)
        {
            if (faceDetectors[maxIndex].transform.position.y < faceDetectors[i].transform.position.y)
            {
                maxIndex = i;
            }
        }
        return maxIndex;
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
