using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Rendering;

[Serializable]
public class GenreNoms
{
    public string genre;
    public List<string> names;
}

[CreateAssetMenu(menuName = "Character/Species")]
public class Species_SO : ScriptableObject
{
    public enum gender { Male, Female };
    public gender speciesGender;
    [ShowInInspector] public List<GenreNoms> characterNames; // liste qui combine genres et noms
    [ShowInInspector] public List<CryptexRow_SC> speciesCryptexRows;
    public Appearance_SC speciesAppearances;
}