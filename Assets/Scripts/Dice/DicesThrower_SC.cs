using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class DicesThrower_SC : MonoBehaviour
{
    public List<GameObject> dices;

    [Button(ButtonSizes.Large)]
    private void ThrowDices()
    {
        foreach (GameObject dice in dices)
        {
            dice.GetComponent<DiceManager_SC>().ThrowDice();
        }
    }
    
    [Button(ButtonSizes.Large)]
    private void ChangeDicesCenter()
    {
        foreach (GameObject dice in dices)
        {
            dice.GetComponent<DiceManager_SC>().ChangeCenterOfMass();
        }
    }
    
    [Button(ButtonSizes.Large)]
    private void ResetDicesCenter()
    {
        foreach (GameObject dice in dices)
        {
            dice.GetComponent<DiceManager_SC>().ResetCenterOfMass();
        }
    }
}
