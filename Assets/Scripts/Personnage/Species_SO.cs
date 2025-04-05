using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Character/Species")]
public class Species_SO : ScriptableObject
{
    public List<string> characterNames;
    public List<Dice_SC> speciesDices;
    public Appearance_SC speciesAppearances;
}