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
}
