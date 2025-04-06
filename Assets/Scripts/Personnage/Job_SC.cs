using System;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Character/Job")]
public class Job_SC : ScriptableObject
{
    private int[] aze;
    public string jobName;
    // l'échelon d'un métier est déterminé au moment de la création de personnage, comme c'est une valeur variable, elle ne fait pas partie du SO
    public SerializedDictionary<int[], ItemsInfo_SC> craftableObjects; // liste des éléments craftable, ils dépendent du métier et sont rangé en fonction de l'échelon du métier
    // ajouter la capacité passive du métier (probablement une classe compétence)
    [ShowInInspector] public List<Dice_SC> jobDices;
}