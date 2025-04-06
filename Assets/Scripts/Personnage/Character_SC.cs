using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;

public class Identity_SC : MonoBehaviour
{
    #region Character identity values
    public enum speciesType
    {
        Blaireau,
        Ecureuil,
        Herisson,
        Hermine,
        Souris
    }
    
    [Header("Espèce")]
    public speciesType species;
    public List<Species_SO> possibleSpecies;
    public Species_SO actualSpecies;
    
    [Header("Background")]
    public int characterAge;
    public List<Character_SC> characterFamily;
    public List<Character_SC> characterParents;
    
    [Header("Paramètres de la fiche de personnage")]
    public List<Color> identityPrimaryColorsList;
    public List<Color> identitySecondaryColorsList;
    public List<Sprite> identityPatternsList;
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
    [Header("Caractéristiques")]
    public string characterGender;
    public string characterName;
    public List<Dice_SC> characterDices;
    public List<Job_SC> possibleJobs;
    public Job_SC characterJob;
    public int characterLevel;
    public List<Feat_SC> characterFeat;
    
    [Header("Statistiques")]
    public int hp;
    public int armor;
    public int endurance;
    public int speed;
    public int strength;
    public int agility;
    public int constitution;
    public int perception;
    public int knowledge;
    public int willpower;
    public int luck;
    public int money;
    public int initiative;
    public int hunger;
    public int carryCapacity;
    
    #endregion

    private void Awake()
    {
        IdentitySetup();
        PrimaryCaracteristicSetup();
    }

    // Définit les paramètres généraux d'espèce, d'aparence et de fiche de personnage
    #region Identity setup 
    private void IdentitySetup()
    {
        DefineSpecies();
        DefineAppearance();
        DefineCharacterSheetColors();
    }

    private void DefineSpecies() //détermine l'espèce du personnage en fonction de la valeur de l'enum "speciesType"
    {
        switch (species)
        {
            case speciesType.Blaireau:
                actualSpecies = possibleSpecies.Find(x => x.name.ToString() == "Blaireau_Species");
                break;
            case speciesType.Ecureuil:
                actualSpecies = possibleSpecies.Find(x => x.name.ToString() == "Ecureuil_Species");
                break;
            case speciesType.Herisson:
                actualSpecies = possibleSpecies.Find(x => x.name.ToString() == "Herisson_Species");
                break;
            case speciesType.Hermine:
                actualSpecies = possibleSpecies.Find(x => x.name.ToString() == "Hermine_Species");
                break;
            case speciesType.Souris:
                actualSpecies = possibleSpecies.Find(x => x.name.ToString() == "Souris_Species");
                break;
        }
    }

    private void DefineAppearance() //détermine l'apparence du personnage en prennant des éléments aléatoires parmi les listes de parties de corps associées à l'espèce
    {
        eyes = actualSpecies.speciesAppearances.eyes.Count > 0 ? actualSpecies.speciesAppearances.eyes[Random.Range(0, actualSpecies.speciesAppearances.eyes.Count)] : null;
        ears = actualSpecies.speciesAppearances.ears.Count > 0 ? actualSpecies.speciesAppearances.ears[Random.Range(0, actualSpecies.speciesAppearances.ears.Count)] : null;
        body = actualSpecies.speciesAppearances.body.Count > 0 ? actualSpecies.speciesAppearances.body[Random.Range(0, actualSpecies.speciesAppearances.body.Count)] : null;
        thigh = actualSpecies.speciesAppearances.thigh.Count > 0 ? actualSpecies.speciesAppearances.thigh[Random.Range(0, actualSpecies.speciesAppearances.thigh.Count)] : null;
        calf = actualSpecies.speciesAppearances.calf.Count > 0 ? actualSpecies.speciesAppearances.calf[Random.Range(0, actualSpecies.speciesAppearances.calf.Count)] : null;
        feet = actualSpecies.speciesAppearances.feet.Count > 0 ? actualSpecies.speciesAppearances.feet[Random.Range(0, actualSpecies.speciesAppearances.feet.Count)] : null;
        arms = actualSpecies.speciesAppearances.arms.Count > 0 ? actualSpecies.speciesAppearances.arms[Random.Range(0, actualSpecies.speciesAppearances.arms.Count)] : null;
        forearms = actualSpecies.speciesAppearances.forearms.Count > 0 ? actualSpecies.speciesAppearances.forearms[Random.Range(0, actualSpecies.speciesAppearances.forearms.Count)] : null;
        hands = actualSpecies.speciesAppearances.hands.Count > 0 ? actualSpecies.speciesAppearances.hands[Random.Range(0, actualSpecies.speciesAppearances.hands.Count)] : null;
        tail = actualSpecies.speciesAppearances.tail.Count > 0 ? actualSpecies.speciesAppearances.tail[Random.Range(0, actualSpecies.speciesAppearances.tail.Count)] : null;
    }

    private void DefineCharacterSheetColors() //détermine aléatoirement les éléments graphiques de la fiche de personnage (couleurs 1 et 2 + motifs)
    {
        identityPrimaryColor = identityPrimaryColorsList.Count > 0 ? identityPrimaryColorsList[Random.Range(0, identityPrimaryColorsList.Count)] : Color.clear;
        identitySecondaryColor = identitySecondaryColorsList.Count > 0 ? identitySecondaryColorsList[Random.Range(0, identitySecondaryColorsList.Count)] : Color.clear;
        identityPattern = identityPatternsList.Count > 0 ? identityPatternsList[Random.Range(0, identityPatternsList.Count)] : null;
    }
    
    #endregion

    // Définit les caractéristiques de base du personnage telles que son nom, ses dés de base, son métier...
    #region Primary caracteristics setup
    private void PrimaryCaracteristicSetup()
    {
        DefineGenderAndName();
        DefineJob();
        DefineStartingDices();
        DefineFeats();
    }

    private void DefineGenderAndName()
    {
        characterGender = ((Species_SO.gender)Random.Range(0, 2)).ToString();
        List<string> genderNames = new List<string>();
        switch (characterGender)
        {
            case "Male":
                foreach (var pairGender in actualSpecies.characterNames)
                {
                    if (pairGender.genre == "Male")
                    {
                        foreach (string names in pairGender.names)
                        {
                            genderNames.Add(names);
                        }
                    }
                }
                break;
            case "Female":
                foreach (var pairGender in actualSpecies.characterNames)
                {
                    if (pairGender.genre == "Female")
                    {
                        foreach (string names in pairGender.names)
                        {
                            genderNames.Add(names);
                        }
                    }
                }
                break;
        }
        characterName = genderNames.Count > 0 ? genderNames[Random.Range(0, genderNames.Count)] : null;
    }

    private void DefineJob()
    {
        characterJob = possibleJobs[Random.Range(0, possibleJobs.Count)];
    }
    
    #region NewCharacterDice
        private void DefineStartingDices()
        {
            characterDices.Clear();

            DefineBaseDice();
            DefineSpeciesDices();
            DefineJobDices();
        }
        private void DefineBaseDice()
        {
            Dice_SC baseDice = new Dice_SC();
            baseDice.diceID = "BaseDice";
            characterDices.Add(baseDice);
        }
        private void DefineSpeciesDices()
        {
            if (actualSpecies.speciesDices != null && actualSpecies.speciesDices.Count > 0)
            {
                foreach (var dice in actualSpecies.speciesDices)
                {
                    Dice_SC newDice;
                    newDice = dice;
                    newDice.diceID = "speciesDices" + actualSpecies.speciesDices.IndexOf(dice);
                    characterDices.Add(newDice);
                }
            }
        }
        private void DefineJobDices()
        {
            if (characterJob.jobDices != null && characterJob.jobDices.Count > 0)
            {
                foreach (var dice in characterJob.jobDices)
                {
                    Dice_SC newDice;
                    newDice = dice;
                    newDice.diceID = "jobDices" + characterJob.jobDices.IndexOf(dice);
                    characterDices.Add(newDice);
                }
            }
        }
        
    #endregion
    
    private void DefineFeats()
    {
        //ajouter la répartition des traits de base
    }

    #endregion
    
    //Détermine les dés de départs du personnage en fonction de son espèce et son métier (et ajoute un dé standard)
}