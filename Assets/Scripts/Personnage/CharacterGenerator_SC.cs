using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class CharacterGenerator_SC : MonoBehaviour
{
    #region Variables
    public enum speciesType
    {
        Blaireau,
        Ecureuil,
        Herisson,
        Hermine,
        Souris
    }
    
    public enum jobType
    {
        Mage,
        Ranger,
        Rogue,
        Warrior
    }
    
    [Header("CharacterReferences")]
    public GameObject undefinedCharacter;
    public Character_SC newCharacterSheet;
    
    [Header("PrimaryStats")]
    public List<Species_SO> possibleSpecies;
    public List<Job_SO> possibleJobs;
    
    [Header("CharacterSheetColors")]
    public List<Color> identityPrimaryColorsList;
    public List<Color> identitySecondaryColorsList;
    public List<Sprite> identityPatternsList;
    
    [Header("Defined character generation")]
    public speciesType definedSpecies;
    public jobType definedJob;
    public Color definedPrimaryColor;
    public Color definedSecondaryColor;
    public Sprite definedPattern;
    public string definedGender;
    public string definedName;
    
    #endregion
    
    #region Random genration
    
        [Button(ButtonSizes.Large)]
        private void GenerateRandomCharacter()
        {
            newCharacterSheet = null;
            newCharacterSheet = Instantiate(undefinedCharacter.GetComponent<Character_SC>());
            RandomIdentitySetup();
            RandomCaracteristicSetup();
            CryptexSetup();
            DefineFeats();
            newCharacterSheet.ResetAllBaseValue();
            newCharacterSheet.gameObject.name = newCharacterSheet.characterName;
            newCharacterSheet.cryptexManager.Setup();
            newCharacterSheet = null;
        }
        // Définit de façon aléatoire les paramètres généraux d'espèce, d'apparence et de fiche de personnage
        #region Random Identity setup 
        private void RandomIdentitySetup()
        {
            RandomSpecies();
            RandomAppearance();
            RandomCharacterSheetColors();
        }

        private void RandomSpecies() //détermine l'espèce du personnage de façon aléatoire parmi les possibilitées de l'enum "speciesType"
        {
            int randomIndex = Random.Range(0, possibleSpecies.Count);
            switch (randomIndex)
            {
                case 0:
                    newCharacterSheet.actualSpecies = possibleSpecies.Find(x => x.name.ToString() == "Blaireau_Species");
                    newCharacterSheet.actualSpeciesType = speciesType.Blaireau;
                    break;
                case 1:
                    newCharacterSheet.actualSpecies = possibleSpecies.Find(x => x.name.ToString() == "Ecureuil_Species");
                    newCharacterSheet.actualSpeciesType = speciesType.Ecureuil;
                    break;
                case 2:
                    newCharacterSheet.actualSpecies = possibleSpecies.Find(x => x.name.ToString() == "Herisson_Species");
                    newCharacterSheet.actualSpeciesType = speciesType.Herisson;
                    break;
                case 3:
                    newCharacterSheet.actualSpecies = possibleSpecies.Find(x => x.name.ToString() == "Hermine_Species");
                    newCharacterSheet.actualSpeciesType = speciesType.Hermine;
                    break;
                case 4:
                    newCharacterSheet.actualSpecies = possibleSpecies.Find(x => x.name.ToString() == "Souris_Species");
                    newCharacterSheet.actualSpeciesType = speciesType.Souris;
                    break;
            }
        }

        private void RandomAppearance() //détermine l'apparence du personnage en prennant des éléments aléatoires parmi les listes de parties de corps associées à l'espèce
        {
            newCharacterSheet.eyes.GetComponent<SpriteRenderer>().sprite = newCharacterSheet.actualSpecies.speciesAppearances.eyes.Count > 0 ? newCharacterSheet.actualSpecies.speciesAppearances.eyes[Random.Range(0, newCharacterSheet.actualSpecies.speciesAppearances.eyes.Count)] : null;
            newCharacterSheet.ears.GetComponent<SpriteRenderer>().sprite = newCharacterSheet.actualSpecies.speciesAppearances.ears.Count > 0 ? newCharacterSheet.actualSpecies.speciesAppearances.ears[Random.Range(0, newCharacterSheet.actualSpecies.speciesAppearances.ears.Count)] : null;
            newCharacterSheet.body.GetComponent<SpriteRenderer>().sprite = newCharacterSheet.actualSpecies.speciesAppearances.body.Count > 0 ? newCharacterSheet.actualSpecies.speciesAppearances.body[Random.Range(0, newCharacterSheet.actualSpecies.speciesAppearances.body.Count)] : null;
            newCharacterSheet.thigh.GetComponent<SpriteRenderer>().sprite = newCharacterSheet.actualSpecies.speciesAppearances.thigh.Count > 0 ? newCharacterSheet.actualSpecies.speciesAppearances.thigh[Random.Range(0, newCharacterSheet.actualSpecies.speciesAppearances.thigh.Count)] : null;
            newCharacterSheet.calf.GetComponent<SpriteRenderer>().sprite = newCharacterSheet.actualSpecies.speciesAppearances.calf.Count > 0 ? newCharacterSheet.actualSpecies.speciesAppearances.calf[Random.Range(0, newCharacterSheet.actualSpecies.speciesAppearances.calf.Count)] : null;
            newCharacterSheet.feet.GetComponent<SpriteRenderer>().sprite = newCharacterSheet.actualSpecies.speciesAppearances.feet.Count > 0 ? newCharacterSheet.actualSpecies.speciesAppearances.feet[Random.Range(0, newCharacterSheet.actualSpecies.speciesAppearances.feet.Count)] : null;
            newCharacterSheet.arms.GetComponent<SpriteRenderer>().sprite = newCharacterSheet.actualSpecies.speciesAppearances.arms.Count > 0 ? newCharacterSheet.actualSpecies.speciesAppearances.arms[Random.Range(0, newCharacterSheet.actualSpecies.speciesAppearances.arms.Count)] : null;
            newCharacterSheet.forearms.GetComponent<SpriteRenderer>().sprite = newCharacterSheet.actualSpecies.speciesAppearances.forearms.Count > 0 ? newCharacterSheet.actualSpecies.speciesAppearances.forearms[Random.Range(0, newCharacterSheet.actualSpecies.speciesAppearances.forearms.Count)] : null;
            newCharacterSheet.hands.GetComponent<SpriteRenderer>().sprite = newCharacterSheet.actualSpecies.speciesAppearances.hands.Count > 0 ? newCharacterSheet.actualSpecies.speciesAppearances.hands[Random.Range(0, newCharacterSheet.actualSpecies.speciesAppearances.hands.Count)] : null;
            newCharacterSheet.tail.GetComponent<SpriteRenderer>().sprite = newCharacterSheet.actualSpecies.speciesAppearances.tail.Count > 0 ? newCharacterSheet.actualSpecies.speciesAppearances.tail[Random.Range(0, newCharacterSheet.actualSpecies.speciesAppearances.tail.Count)] : null;
        }

        private void RandomCharacterSheetColors() //détermine aléatoirement les éléments graphiques de la fiche de personnage (couleurs 1 et 2 + motifs)
        {
            newCharacterSheet.identityPrimaryColor = identityPrimaryColorsList.Count > 0 ? identityPrimaryColorsList[Random.Range(0, identityPrimaryColorsList.Count)] : Color.clear;
            newCharacterSheet.identitySecondaryColor = identitySecondaryColorsList.Count > 0 ? identitySecondaryColorsList[Random.Range(0, identitySecondaryColorsList.Count)] : Color.clear;
            newCharacterSheet.identityPattern = identityPatternsList.Count > 0 ? identityPatternsList[Random.Range(0, identityPatternsList.Count)] : null;
        }
        
        #endregion

        // Définit de façon aléatoire les caractéristiques du personnage suivante : son nom, son genre et son métier
        #region Random name and job setup
        private void RandomCaracteristicSetup()
        {
            RandomGenderAndName();
            RandomJob();
        }

        private void RandomGenderAndName() // détermine aléatoirement un genre et un nom parmis le groupe de nom du genre de l'espèce
        {
            newCharacterSheet.characterGender = ((Species_SO.gender)Random.Range(0, 2)).ToString();
            List<string> genderNames = new List<string>();
            switch (newCharacterSheet.characterGender)
            {
                case "Male":
                    foreach (var pairGender in newCharacterSheet.actualSpecies.characterNames)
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
                    foreach (var pairGender in newCharacterSheet.actualSpecies.characterNames)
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
            newCharacterSheet.characterName = genderNames.Count > 0 ? genderNames[Random.Range(0, genderNames.Count)] : null;
        }

        private void RandomJob() // détermine aléatoirement un métier en fonction de ceux disponibles dans la liste "possibleJobs"
        {
            newCharacterSheet.characterJob = possibleJobs[Random.Range(0, possibleJobs.Count)];
            
            newCharacterSheet.jobLevel = 1;
            int rng = Random.Range(1,101);
            while (rng <= 40 && newCharacterSheet.jobLevel < 5)
            {
                rng = Random.Range(1,101);
                newCharacterSheet.jobLevel++;
            }
        }
        
        #endregion
        
    #endregion
    
    // génère un personnage avec certaines de ses caractéristiques déjà définies (espèce, métier, couleurs et motifs de fiche, genre et nom)
    #region Defined generation
    
        [Button(ButtonSizes.Large)]
        private void GenerateDefinedCharacter()
        {
            newCharacterSheet = null;
            newCharacterSheet = Instantiate(undefinedCharacter.GetComponent<Character_SC>());
            DefinedIdentitySetup();
            DefinedCaracteristicSetup();
            CryptexSetup();
            DefineFeats();
            newCharacterSheet.ResetAllBaseValue();
            newCharacterSheet.gameObject.name = newCharacterSheet.characterName;
            newCharacterSheet.cryptexManager.Setup();
            newCharacterSheet = null;
        }

        // détermine l'espèce et les couleur et le motif de la fiche de personnage du personnage
        #region Defined Identity Setup
        private void DefinedIdentitySetup()
        {
            DefineSpecies();
            RandomAppearance();
            DefinedCharacterSheetColors();
        }
        private void DefineSpecies() // détermine l'espèce du personnage en fonction de la valeur de l'enum "definedSpecies"
        {
            switch (definedSpecies)
            {
                case speciesType.Blaireau:
                    newCharacterSheet.actualSpecies = possibleSpecies.Find(x => x.name.ToString() == "Blaireau_Species");
                    newCharacterSheet.actualSpeciesType = speciesType.Blaireau;
                    break;
                case speciesType.Ecureuil:
                    newCharacterSheet.actualSpecies = possibleSpecies.Find(x => x.name.ToString() == "Ecureuil_Species");
                    newCharacterSheet.actualSpeciesType = speciesType.Ecureuil;
                    break;
                case speciesType.Herisson:
                    newCharacterSheet.actualSpecies = possibleSpecies.Find(x => x.name.ToString() == "Herisson_Species");
                    newCharacterSheet.actualSpeciesType = speciesType.Herisson;
                    break;
                case speciesType.Hermine:
                    newCharacterSheet.actualSpecies = possibleSpecies.Find(x => x.name.ToString() == "Hermine_Species");
                    newCharacterSheet.actualSpeciesType = speciesType.Hermine;
                    break;
                case speciesType.Souris:
                    newCharacterSheet.actualSpecies = possibleSpecies.Find(x => x.name.ToString() == "Souris_Species");
                    newCharacterSheet.actualSpeciesType = speciesType.Souris;
                    break;
            }
        }
        private void DefinedCharacterSheetColors() // détermine les couleurs et le motif de la fiche de personnage
        {
            newCharacterSheet.identityPrimaryColor = definedPrimaryColor;
            newCharacterSheet.identitySecondaryColor = definedSecondaryColor;
            newCharacterSheet.identityPattern = definedPattern;
        }
        
        #endregion 
        
        // détermine le nom, le genre et le métier du personnage
        #region Defined name and job setup
        private void DefinedCaracteristicSetup()
        {
            DefinedGenderAndName();
            DefinedJob();
        }
        private void DefinedGenderAndName() // détermine le nom et le genre du personnage
        {
            newCharacterSheet.characterGender = definedGender;
            newCharacterSheet.characterName = definedName;
        }
        private void DefinedJob() // détermine le métier du personnage en fonction de la valeur de l'enum "definedJob"
        {
            switch (definedJob)
            {
                case jobType.Mage:
                    newCharacterSheet.characterJob = possibleJobs.Find(x => x.name.ToString() == "Mage_Job");
                    break;
                case jobType.Ranger:
                    newCharacterSheet.characterJob = possibleJobs.Find(x => x.name.ToString() == "Ranger_Job");
                    break;
                case jobType.Rogue:
                    newCharacterSheet.characterJob = possibleJobs.Find(x => x.name.ToString() == "Rogue_Job");
                    break;
                case jobType.Warrior:
                    newCharacterSheet.characterJob = possibleJobs.Find(x => x.name.ToString() == "Warrior_Job");
                    break;
            }
            
            newCharacterSheet.jobLevel = 1;
            int rng = Random.Range(1,101);
            while (rng <= 40 && newCharacterSheet.jobLevel < 5)
            {
                rng = Random.Range(1,101);
                newCharacterSheet.jobLevel++;
            }
        }
        
        #endregion
    
    #endregion
    
    // Détermine quels seront les dés de base en fonction de l'espèce, du métier et du dé standard
    #region Cryptex setup
    
    private void CryptexSetup()
    {
        newCharacterSheet.characterCryptexRows.Clear();

        DefineBaseCryptexRow();
        DefineSpeciesDCryptexRows();
        DefineJobCryptexRows();
    }
    private void DefineBaseCryptexRow() // ajoute un dé standard à 6 faces toutes différentes
    {
        CryptexRow_SC baseCryptexRow = new CryptexRow_SC();
        baseCryptexRow.cryptexRowID = "BaseCryptexRow";
        newCharacterSheet.characterCryptexRows.Add(baseCryptexRow);
    }
    private void DefineSpeciesDCryptexRows() // ajoute les dés liés à l'espèce du personnage
    {
        if (newCharacterSheet.actualSpecies.speciesCryptexRows != null && newCharacterSheet.actualSpecies.speciesCryptexRows.Count > 0)
        {
            foreach (var cryptexRow in newCharacterSheet.actualSpecies.speciesCryptexRows)
            {
                CryptexRow_SC newCryptexRow = new CryptexRow_SC(cryptexRow);
                newCryptexRow.cryptexRowID = "SpeciesCryptexRow" + newCharacterSheet.actualSpecies.speciesCryptexRows.IndexOf(cryptexRow);
                newCharacterSheet.characterCryptexRows.Add(newCryptexRow);
            }
        }
    }
    private void DefineJobCryptexRows() // ajoute les dés liés au métier du personnage
    {
        if (newCharacterSheet.characterJob.jobCryptexRows != null && newCharacterSheet.characterJob.jobCryptexRows.Count > 0)
        {
            
            foreach (var cryptexRow in newCharacterSheet.characterJob.jobCryptexRows)
            {
                CryptexRow_SC newCryptexRow = new CryptexRow_SC(cryptexRow);
                newCryptexRow.cryptexRowID = "JobCryptexRow" + newCharacterSheet.characterJob.jobCryptexRows.IndexOf(cryptexRow);
                newCharacterSheet.characterCryptexRows.Add(newCryptexRow);
            }
        }
    }
        
    #endregion

    private void DefineFeats()
    {
        //ajouter la répartition des traits de base
    }
}