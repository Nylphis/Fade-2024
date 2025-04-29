using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

public class DiceManager_SC : MonoBehaviour
{
    #region Variables
    
    public GameObject[] faceDetectors;
    
    [SerializeField] private int throwForce = 5;
    [SerializeField] private int throwTorque = 5;
    [SerializeField] private float maxVelocity = 20f;

    private bool hasLanded;
    private bool canCheckLanding;
    private Rigidbody rb;

    #endregion

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (!hasLanded && canCheckLanding && CheckIfObjectStopped())
        {
            hasLanded = true;
            canCheckLanding = false;
            int indexResult = FindFaceResult();
            Debug.Log(faceDetectors[indexResult].ToString());
        }
    }

    //regarde si l'objet est à l'arrêt (avec une légère marge d'erreur au cas où)
    private bool CheckIfObjectStopped()
    {
        float velocityThreshold = 0.01f;
        if (rb.linearVelocity.magnitude < velocityThreshold && rb.angularVelocity.magnitude < velocityThreshold)
        {
            return true;
        }
        return false;
    }

    //retourne l'index de la face supérieur du dé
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
    public void ThrowDice()
    {
        SetInitialState();
        hasLanded = false;
        StartCoroutine(EnableLandingCheckAfterDelay(0.5f));
    }
    
    //initialise des valeurs de poussée et de rotation pour simuler un lancé
    private void SetInitialState()
    {
        float RandomSigned(float value)
        {
            return value * (Random.value < 0.5f ? 1f : -1f);
        }
        
        float x = RandomSigned(Random.Range(throwForce * 0.8f, throwForce));
        float y = RandomSigned(Random.Range(throwForce * 0.8f, throwForce));
        float z = RandomSigned(Random.Range(throwForce * 0.8f, throwForce));
        Vector3 force = new Vector3(x, -y, z);

        x = RandomSigned(Random.Range(throwTorque * 0.8f, throwTorque));
        y = RandomSigned(Random.Range(throwTorque * 0.8f, throwTorque));
        z = RandomSigned(Random.Range(throwTorque * 0.8f, throwTorque));
        Vector3 torque = new Vector3(x, y, z);

        rb.maxAngularVelocity = maxVelocity;
        rb.maxAngularVelocity = maxVelocity;
        rb.AddTorque(torque, ForceMode.Impulse);
        rb.AddForce(force, ForceMode.Impulse);
    }
    
    private IEnumerator EnableLandingCheckAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        canCheckLanding = true;
    }
}
