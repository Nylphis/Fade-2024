using Sirenix.OdinInspector;
using UnityEngine;

public class DiceTestRotation_SC : MonoBehaviour
{
    public Vector3 addToRotation;
    
    private Quaternion actualRotation;
    
    [Button(ButtonSizes.Large)]
    private void ChangeRotation()
    {
        actualRotation = gameObject.transform.rotation;
        gameObject.transform.rotation = Quaternion.Euler(actualRotation.eulerAngles + addToRotation);
    }
    
    [Button(ButtonSizes.Large)]
    private void ResetRotation()
    {
        gameObject.transform.rotation = Quaternion.identity;
        actualRotation = gameObject.transform.rotation;
    }
}
