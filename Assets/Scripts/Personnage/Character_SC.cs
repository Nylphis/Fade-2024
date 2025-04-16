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
    
    [Header("Background")]
    public Species_SO actualSpecies;
    public int characterAge;
    public List<Character_SC> characterFamily;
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
    [Header("Caractéristiques")]
    public string characterGender;
    public string characterName;
    public List<Dice_SC> characterDices;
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
}