using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class DiceManager_SC : MonoBehaviour
{
    #region Variables
    
    public enum FaceToChange
    {
        Agility,
        Constitution,
        Knowledge,
        Perception,
        Strength,
        Wisdom
    }
    
    public GameObject[] faceDetectors;
    
    [Header("Thowing parameters")]
    [SerializeField] private int throwForce = 5;
    [SerializeField] private int throwTorque = 5;
    [SerializeField] private float maxVelocity = 20f;
    
    [Header("Cheat parameters")]
    [SerializeField] private FaceToChange faceToChange;
    [SerializeField] private bool isPositiveChange;
    [SerializeField] [Range(0, 0.5f)] private float centerModifierValue; //valeur qui doit être comprise entre 0 (le centre de l'objet) et ici 0.4 (distance entre le centre et la face externe de l'objet)
    
    private bool hasLanded;
    private bool canCheckLanding;
    private Rigidbody rb;
    private Vector3 defaultCenter = Vector3.zero; 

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
    
    #region Throwing
    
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
    

    #endregion

    #region Change center of mass

    [Button(ButtonSizes.Large)]
    public void ChangeCenterOfMass()
    {
        ResetCenterOfMass();
        
        switch (faceToChange)
        {
            case FaceToChange.Agility:
                if (isPositiveChange)
                {
                    rb.centerOfMass = new Vector3(0, 0, -centerModifierValue);
                }
                else
                {
                    rb.centerOfMass = new Vector3(0, 0, centerModifierValue);
                }
                break;
            case FaceToChange.Constitution:
                if (isPositiveChange)
                {
                    rb.centerOfMass = new Vector3(0, -centerModifierValue, 0);
                }
                else
                {
                    rb.centerOfMass = new Vector3(0, centerModifierValue, 0);
                }
                break;
            case FaceToChange.Knowledge:
                if (isPositiveChange)
                {
                    rb.centerOfMass = new Vector3(-centerModifierValue, 0, 0);
                }
                else
                {
                    rb.centerOfMass = new Vector3(centerModifierValue, 0, 0);
                }
                break;
            case FaceToChange.Perception:
                if (isPositiveChange)
                {
                    rb.centerOfMass = new Vector3(0, centerModifierValue, 0);
                }
                else
                {
                    rb.centerOfMass = new Vector3(0, -centerModifierValue, 0);
                }
                break;
            case FaceToChange.Strength:
                if (isPositiveChange)
                {
                    rb.centerOfMass = new Vector3(centerModifierValue, 0, 0);
                }
                else
                {
                    rb.centerOfMass = new Vector3(-centerModifierValue, 0, 0);
                }
                break;
            case FaceToChange.Wisdom:
                if (isPositiveChange)
                {
                    rb.centerOfMass = new Vector3(0, 0, -centerModifierValue);
                }
                else
                {
                    rb.centerOfMass = new Vector3(0, 0, centerModifierValue);
                }
                break;
        }
    }
    
    [Button(ButtonSizes.Large)]
    public void ResetCenterOfMass()
    {
        rb.centerOfMass = defaultCenter;
    }

    #endregion

    #region Physics simulation

    private void SimulatePhysics()
    {
        Physics.simulationMode = SimulationMode.Script;
        for (int i = 0; i < 500; i++)
        {
            Physics.Simulate(Time.fixedDeltaTime);
        }

        Physics.simulationMode = SimulationMode.FixedUpdate;

        FindFaceResult();
        SetInitialState();
        
    }

    #endregion
    
}
