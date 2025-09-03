using System;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using Random = System.Random;

public class Identity_SC : MonoBehaviour
{
    [FoldoutGroup("Identity")] [Header("Background")]
    [FoldoutGroup("Identity")] public Species_SO actualSpecies;
    [FoldoutGroup("Identity")] public CharacterGenerator_SC.speciesType actualSpeciesType;
    [FoldoutGroup("Identity")] public int characterAge;
    [FoldoutGroup("Identity")] public bool isFromFamily;
    [FoldoutGroup("Identity")] public List<Character_SC> characterFamily;
    [FoldoutGroup("Identity")] public bool isBorn;
    [FoldoutGroup("Identity")] public List<Character_SC> characterParents;
    
    [FoldoutGroup("Identity")] [Header("Paramètres de la fiche de personnage")]
    [FoldoutGroup("Identity")] public Color identityPrimaryColor;
    [FoldoutGroup("Identity")] public Color identitySecondaryColor;
    [FoldoutGroup("Identity")] public Sprite identityPattern;
    
    [FoldoutGroup("Identity/Appearence")] public Appearance_SO physicalAppearance;
    [FoldoutGroup("Identity/Appearence")] public GameObject eyes;
    [FoldoutGroup("Identity/Appearence")] public GameObject ears;
    [FoldoutGroup("Identity/Appearence")] public GameObject body;
    [FoldoutGroup("Identity/Appearence")] public GameObject thigh;
    [FoldoutGroup("Identity/Appearence")] public GameObject calf;
    [FoldoutGroup("Identity/Appearence")] public GameObject feet;
    [FoldoutGroup("Identity/Appearence")] public GameObject arms;
    [FoldoutGroup("Identity/Appearence")] public GameObject forearms;
    [FoldoutGroup("Identity/Appearence")] public GameObject hands;
    [FoldoutGroup("Identity/Appearence")] public GameObject tail;
}

public class Character_SC : Identity_SC
{
    #region Variables
    
    [FoldoutGroup("Character")] [Header("Caractéristiques")]
    [FoldoutGroup("Character")] public string characterGender;
    [FoldoutGroup("Character")] public string characterName;
    [FoldoutGroup("Character")] public GameObject cryptex;
    [FoldoutGroup("Character")] public CryptexManager_SC cryptexManager;
    [FoldoutGroup("Character")] public List<CryptexRow_SC> characterCryptexRows;
    [FoldoutGroup("Character")] public Job_SO characterJob;
    [FoldoutGroup("Character")] public int jobLevel;
    [FoldoutGroup("Character")] public List<Feat_S0> characterFeat;
    
    [FoldoutGroup("Character/Stats")] [Header("Potentials")]
    [FoldoutGroup("Character/Stats")] public int agility;
    [FoldoutGroup("Character/Stats")] public int constitution;
    [FoldoutGroup("Character/Stats")] public int knowledge;
    [FoldoutGroup("Character/Stats")] public int perception;
    [FoldoutGroup("Character/Stats")] public int strength;
    [FoldoutGroup("Character/Stats")] public int willpower;
    
    // Actuellement seule les caractérisiques de base sont calculées
    [FoldoutGroup("Character/Stats")] [Header("Statistiques")]
    [FoldoutGroup("Character/Stats")] public int baseEndurance;
    [FoldoutGroup("Character/Stats")] public int actualEndurance;
    [FoldoutGroup("Character/Stats")] public int baseArmor;
    [FoldoutGroup("Character/Stats")] public int actualArmor;
    [FoldoutGroup("Character/Stats")] public int baseMoral;
    [FoldoutGroup("Character/Stats")] public int actualMoral;
    [FoldoutGroup("Character/Stats")] public int baseSpeed;
    [FoldoutGroup("Character/Stats")] public int actualSpeed;
    [FoldoutGroup("Character/Stats")] public int baseCarryCapacity;
    [FoldoutGroup("Character/Stats")] public int actualCarryCapacity;
    [FoldoutGroup("Character/Stats")] public int baseInitiative;
    [FoldoutGroup("Character/Stats")] public int actualInitiative;
    
    [FoldoutGroup("Character/Stats")] [Header("Autres stats")]
    [FoldoutGroup("Character/Stats")] public int luck;
    [FoldoutGroup("Character/Stats")] public int hunger;
    [FoldoutGroup("Character/Stats")] public int money;
    
    [FoldoutGroup("Character/Inventory")] [Header("Inventory")]
    [FoldoutGroup("Character/Inventory")] public Inventory_SC inventory;
    [FoldoutGroup("Character/Inventory")] public UI_Inventory_SC uiInventory;
    
    
    #endregion

    private void Awake()
    {
        inventory = new Inventory_SC();
        uiInventory.SetInventory(inventory);
    }

    // Recalcule toutes les valeurs de base du personnage
    #region First carac setup

    [Button(ButtonSizes.Large)]
    public void ResetAllBaseValue()
    {
        ClearPotentials();
        ClearStats();
        ClearLuckHungerAndMoney();
        CalculatePotentials();
        CalculateStatistics();
        CalculateLuckHungerAndMoney();
    }
    
    private void CalculatePotentials()
    {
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
    }

    private void CalculateStatistics()
    {
        baseEndurance = 20 + constitution;
        baseMoral = 10 + (willpower / 2);
        baseSpeed = 10 + agility;
        baseCarryCapacity = 4 + (strength / 2);
        baseInitiative = 3 + agility + perception;
    }

    // Ces trois caractéristiques découlent de valeurs aléatoires, elles sont donc gérées à part
    private void CalculateLuckHungerAndMoney()
    {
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

        money = rng.Next(80, 120);
    }

    private void ClearPotentials() //Remet les valeurs des potentiels à zéro
    {
        agility = 0;
        constitution = 0;
        knowledge = 0;
        perception = 0;
        willpower = 0;
        strength = 0;
    }
    private void ClearStats() // Remet les valeurs statistiques à zéro
    {
        baseEndurance = 0;
        baseArmor = 0;
        baseMoral = 0;
        baseSpeed = 0;
        baseCarryCapacity = 0;
        baseInitiative = 0;
    }

    private void ClearLuckHungerAndMoney()
    {
        luck = 0;
        hunger = 0;
        money = 0;
    }

    #endregion

    #region Update actual values

    [Button(ButtonSizes.Large)]
    private void UpdateActualValues()
    {
        actualEndurance += baseEndurance;
        actualArmor += baseArmor;
        actualMoral += baseMoral;
        actualSpeed += baseSpeed;
        actualCarryCapacity += baseCarryCapacity;
        actualInitiative += baseInitiative;
    }

    [Button(ButtonSizes.Large)]
    private void ClearActualValues()
    {
        actualEndurance = 0;
        actualArmor = 0;
        actualMoral = 0;
        actualSpeed = 0;
        actualCarryCapacity = 0;
        actualInitiative = 0;
    }

    #endregion
}