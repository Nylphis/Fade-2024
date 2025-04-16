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
    public GameObject undefinCharacter;
    private Character_SC characterSheet;
    
    [Header("PrimaryStats")]
    public speciesType species;
    public jobType jobs;
    public List<Species_SO> possibleSpecies;
    public List<Job_SC> possibleJobs;
    
    [Header("CharacterSheetColors")]
    public List<Color> identityPrimaryColorsList;
    public List<Color> identitySecondaryColorsList;
    public List<Sprite> identityPatternsList;
    
    #endregion

    [Button(ButtonSizes.Large)]
    private void GenerateRandomCharacter()
    {
        characterSheet = null;
        characterSheet = Instantiate(undefinCharacter.GetComponent<Character_SC>());
        RandomIdentitySetup();
        RandomCaracteristicSetup();
        DiceSetup();
        DefineFeats();
        characterSheet = null;
    }

    // Définit de façon aléatoire les paramètres généraux d'espèce, d'apparence et de fiche de personnage
    #region Random Identity setup 
    private void RandomIdentitySetup()
    {
        DefineRandomSpecies();
        DefineRandomAppearance();
        DefineRandomCharacterSheetColors();
    }

    private void DefineRandomSpecies() //détermine l'espèce du personnage de façon aléatoire parmi les possibilitées de l'enum "speciesType"
    {
        int randomIndex = Random.Range(0, possibleSpecies.Count);
        switch (randomIndex)
        {
            case 0:
                characterSheet.actualSpecies = possibleSpecies.Find(x => x.name.ToString() == "Blaireau_Species");
                break;
            case 1:
                characterSheet.actualSpecies = possibleSpecies.Find(x => x.name.ToString() == "Ecureuil_Species");
                break;
            case 2:
                characterSheet.actualSpecies = possibleSpecies.Find(x => x.name.ToString() == "Herisson_Species");
                break;
            case 3:
                characterSheet.actualSpecies = possibleSpecies.Find(x => x.name.ToString() == "Hermine_Species");
                break;
            case 4:
                characterSheet.actualSpecies = possibleSpecies.Find(x => x.name.ToString() == "Souris_Species");
                break;
        }
    }

    private void DefineRandomAppearance() //détermine l'apparence du personnage en prennant des éléments aléatoires parmi les listes de parties de corps associées à l'espèce
    {
        characterSheet.eyes = characterSheet.actualSpecies.speciesAppearances.eyes.Count > 0 ? characterSheet.actualSpecies.speciesAppearances.eyes[Random.Range(0, characterSheet.actualSpecies.speciesAppearances.eyes.Count)] : null;
        characterSheet.ears = characterSheet.actualSpecies.speciesAppearances.ears.Count > 0 ? characterSheet.actualSpecies.speciesAppearances.ears[Random.Range(0, characterSheet.actualSpecies.speciesAppearances.ears.Count)] : null;
        characterSheet.body = characterSheet.actualSpecies.speciesAppearances.body.Count > 0 ? characterSheet.actualSpecies.speciesAppearances.body[Random.Range(0, characterSheet.actualSpecies.speciesAppearances.body.Count)] : null;
        characterSheet.thigh = characterSheet.actualSpecies.speciesAppearances.thigh.Count > 0 ? characterSheet.actualSpecies.speciesAppearances.thigh[Random.Range(0, characterSheet.actualSpecies.speciesAppearances.thigh.Count)] : null;
        characterSheet.calf = characterSheet.actualSpecies.speciesAppearances.calf.Count > 0 ? characterSheet.actualSpecies.speciesAppearances.calf[Random.Range(0, characterSheet.actualSpecies.speciesAppearances.calf.Count)] : null;
        characterSheet.feet = characterSheet.actualSpecies.speciesAppearances.feet.Count > 0 ? characterSheet.actualSpecies.speciesAppearances.feet[Random.Range(0, characterSheet.actualSpecies.speciesAppearances.feet.Count)] : null;
        characterSheet.arms = characterSheet.actualSpecies.speciesAppearances.arms.Count > 0 ? characterSheet.actualSpecies.speciesAppearances.arms[Random.Range(0, characterSheet.actualSpecies.speciesAppearances.arms.Count)] : null;
        characterSheet.forearms = characterSheet.actualSpecies.speciesAppearances.forearms.Count > 0 ? characterSheet.actualSpecies.speciesAppearances.forearms[Random.Range(0, characterSheet.actualSpecies.speciesAppearances.forearms.Count)] : null;
        characterSheet.hands = characterSheet.actualSpecies.speciesAppearances.hands.Count > 0 ? characterSheet.actualSpecies.speciesAppearances.hands[Random.Range(0, characterSheet.actualSpecies.speciesAppearances.hands.Count)] : null;
        characterSheet.tail = characterSheet.actualSpecies.speciesAppearances.tail.Count > 0 ? characterSheet.actualSpecies.speciesAppearances.tail[Random.Range(0, characterSheet.actualSpecies.speciesAppearances.tail.Count)] : null;
    }

    private void DefineRandomCharacterSheetColors() //détermine aléatoirement les éléments graphiques de la fiche de personnage (couleurs 1 et 2 + motifs)
    {
        characterSheet.identityPrimaryColor = identityPrimaryColorsList.Count > 0 ? identityPrimaryColorsList[Random.Range(0, identityPrimaryColorsList.Count)] : Color.clear;
        characterSheet.identitySecondaryColor = identitySecondaryColorsList.Count > 0 ? identitySecondaryColorsList[Random.Range(0, identitySecondaryColorsList.Count)] : Color.clear;
        characterSheet.identityPattern = identityPatternsList.Count > 0 ? identityPatternsList[Random.Range(0, identityPatternsList.Count)] : null;
    }
    
    #endregion

    // Définit de façon aléatoire les caractéristiques du personnage suivante : son nom, son genre et son métier
    #region Random name and job setup
    private void RandomCaracteristicSetup()
    {
        DefineRandomGenderAndName();
        DefineRandomJob();
    }

    private void DefineRandomGenderAndName() // détermine aléatoirement un genre et un nom parmis le groupe de nom du genre de l'espèce
    {
        characterSheet.characterGender = ((Species_SO.gender)Random.Range(0, 2)).ToString();
        List<string> genderNames = new List<string>();
        switch (characterSheet.characterGender)
        {
            case "Male":
                foreach (var pairGender in characterSheet.actualSpecies.characterNames)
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
                foreach (var pairGender in characterSheet.actualSpecies.characterNames)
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
        characterSheet.characterName = genderNames.Count > 0 ? genderNames[Random.Range(0, genderNames.Count)] : null;
    }

    private void DefineRandomJob() // détermine aléatoirement un métier en fonction de ceux disponibles dans la liste "possibleJobs"
    {
        characterSheet.characterJob = possibleJobs[Random.Range(0, possibleJobs.Count)];
    }
    
    #endregion
    
    // Détermine quels seront les dés de base en fonction de l'espèce, du métier et du dé standard
    #region Dice setup
    
    private void DiceSetup()
    {
        characterSheet.characterDices.Clear();

        DefineBaseDice();
        DefineSpeciesDices();
        DefineJobDices();
    }
    private void DefineBaseDice() // ajoute un dé standard à 6 faces toutes différentes
    {
        Dice_SC baseDice = new Dice_SC();
        baseDice.diceID = "BaseDice";
        characterSheet.characterDices.Add(baseDice);
    }
    private void DefineSpeciesDices() // ajoute les dés liés à l'espèce du personnage
    {
        if (characterSheet.actualSpecies.speciesDices != null && characterSheet.actualSpecies.speciesDices.Count > 0)
        {
            foreach (var dice in characterSheet.actualSpecies.speciesDices)
            {
                Dice_SC newDice;
                newDice = dice;
                newDice.diceID = "speciesDices" + characterSheet.actualSpecies.speciesDices.IndexOf(dice);
                characterSheet.characterDices.Add(newDice);
            }
        }
    }
    private void DefineJobDices() // ajoute les dés liés au métier du personnage
    {
        if (characterSheet.characterJob.jobDices != null && characterSheet.characterJob.jobDices.Count > 0)
        {
            foreach (var dice in characterSheet.characterJob.jobDices)
            {
                Dice_SC newDice;
                newDice = dice;
                newDice.diceID = "jobDices" + characterSheet.characterJob.jobDices.IndexOf(dice);
                characterSheet.characterDices.Add(newDice);
            }
        }
    }
        
    #endregion
    
    private void DefineSpecies() //détermine l'espèce du personnage en fonction de la valeur de l'enum "speciesType"
    {
        switch (species)
        {
            case speciesType.Blaireau:
                characterSheet.actualSpecies = possibleSpecies.Find(x => x.name.ToString() == "Blaireau_Species");
                break;
            case speciesType.Ecureuil:
                characterSheet.actualSpecies = possibleSpecies.Find(x => x.name.ToString() == "Ecureuil_Species");
                break;
            case speciesType.Herisson:
                characterSheet.actualSpecies = possibleSpecies.Find(x => x.name.ToString() == "Herisson_Species");
                break;
            case speciesType.Hermine:
                characterSheet.actualSpecies = possibleSpecies.Find(x => x.name.ToString() == "Hermine_Species");
                break;
            case speciesType.Souris:
                characterSheet.actualSpecies = possibleSpecies.Find(x => x.name.ToString() == "Souris_Species");
                break;
        }
    }
    private void DefineFeats()
    {
        //ajouter la répartition des traits de base
    }
    
    
    //Détermine les dés de départs du personnage en fonction de son espèce et son métier (et ajoute un dé standard)
}