using System.Collections.Generic;
using UnityEngine;

public class Species_SC
{
    public enum speciesType
    {
        Blaireau,
        Souris,
        Ecureuil,
        Hermine,
        Herisson
    }
    public List<string> characterName;
    public List<Dice_SC> speciesDice;
    public Appearance_SC speciesAppearance;
}