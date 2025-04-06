using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Character/Job")]
public class Job_SC : ScriptableObject
{
    public string jobName;
    // l'échelon d'un métier est déterminé au moment de la création de personnage, comme c'est une valeur variable, elle ne fait pas partie du SO
    public Dictionary<int, int> craftableObjects;
    // ajouter la capacité passive du métier (probablement une classe compétence)
    public List<Dice_SC> joDices;
}