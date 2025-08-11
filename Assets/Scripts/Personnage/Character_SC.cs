using System;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using Random = System.Random;

public class Identity_SC : MonoBehaviour
{
    [Header("Background")]
    public Species_SO actualSpecies;
    public CharacterGenerator_SC.speciesType actualSpeciesType;
    public int characterAge;
    public bool isFromFamily;
    public List<Character_SC> characterFamily;
    public bool isBorn;
    public List<Character_SC> characterParents;
    
    [Header("Paramètres de la fiche de personnage")]
    public Color identityPrimaryColor;
    public Color identitySecondaryColor;
    public Sprite identityPattern;
    
    [Header("Apparence physique")]
    public Appearance_SC physicalAppearance;
    public GameObject eyes;
    public GameObject ears;
    public GameObject body;
    public GameObject thigh;
    public GameObject calf;
    public GameObject feet;
    public GameObject arms;
    public GameObject forearms;
    public GameObject hands;
    public GameObject tail;
}

public class Character_SC : Identity_SC
{
    #region Variables
    
    [Header("Caractéristiques")]
    public string characterGender;
    public string characterName;
    public List<CryptexRow_SC> characterCryptexRows;
    public Job_SO characterJob;
    public int jobLevel;
    public List<Feat_SC> characterFeat;
    
    [Header("Potentials")]
    public int agility;
    public int constitution;
    public int knowledge;
    public int perception;
    public int strength;
    public int willpower;
    
    [Header("Statistiques")]
    public int endurance;
    public int armor;
    public int moral;
    public int speed;
    public int carryCapacity;
    public int initiative;
    
    [Header("Autres stats")]
    public int luck;
    public int hunger;
    public int money;
    
    #endregion
    
    [Button(ButtonSizes.Large)]
    public void RefreshPotentials()
    {
        ClearStats();
        foreach (var cryptexRow in characterCryptexRows)
        {
            foreach (CryptexRow_SC.CryptexFace face in cryptexRow.cryptexFace)
            {
                switch (face.faceType)
                {
                    case CryptexRow_SC.CryptexFace.FaceType.Agility:
                        agility++;
                        break;
                    case CryptexRow_SC.CryptexFace.FaceType.Constitution:
                        constitution++;
                        break;
                    case CryptexRow_SC.CryptexFace.FaceType.Knowledge:
                        knowledge++;
                        break;
                    case CryptexRow_SC.CryptexFace.FaceType.Perception:
                        perception++;
                        break;
                    case CryptexRow_SC.CryptexFace.FaceType.Strengh:
                        strength++;
                        break;
                    case CryptexRow_SC.CryptexFace.FaceType.Willpower:
                        willpower++;
                        break;
                }
            }
        }
        RefreshStatistics();
    }

    private void RefreshStatistics()
    {
        endurance = 20 + constitution;
        moral = 10 + (willpower / 2);
        speed = 10 + agility;
        carryCapacity = 4 + (strength / 2);
        initiative = 3 + agility + perception;
        
        Random rng = new Random();
        luck = (rng.Next(-10, 10) + rng.Next(-10, 10) + rng.Next(-10, 10)) / 3;

        switch (actualSpeciesType)
        {
            case CharacterGenerator_SC.speciesType.Blaireau:
                hunger = (rng.Next(9, 15) + rng.Next(9, 15) + rng.Next(9, 15)) / 3;
                break;
            case CharacterGenerator_SC.speciesType.Ecureuil:
                hunger = (rng.Next(5, 11) + rng.Next(5, 11) + rng.Next(5, 11)) / 3;
                break;
            case CharacterGenerator_SC.speciesType.Herisson:
                hunger = (rng.Next(7, 13) + rng.Next(7, 13) + rng.Next(7, 13)) / 3;
                break;
            case CharacterGenerator_SC.speciesType.Hermine:
                hunger = (rng.Next(7, 13) + rng.Next(7, 13) + rng.Next(7, 13)) / 3;
                break;
            case CharacterGenerator_SC.speciesType.Souris:
                hunger = (rng.Next(5, 11) + rng.Next(5, 11) + rng.Next(5, 11)) / 3;
                break;
        }
    }

    private void ClearStats() // remet toutes les valeurs
    {
        agility = 0;
        constitution = 0;
        knowledge = 0;
        perception = 0;
        willpower = 0;
        strength = 0;
        endurance = 0;
        armor = 0;
        moral = 0;
        speed = 0;
        carryCapacity = 0;
        initiative = 0;
        luck = 0;
        hunger = 0;
        money = 0;
    }
}