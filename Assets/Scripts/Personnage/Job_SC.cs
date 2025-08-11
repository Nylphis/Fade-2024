using System;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using UnityEngine.Rendering;

[Serializable]
public class JobCraftableList
{
    public int jobLevel;
    public ItemsInfo_SC item;
}

[CreateAssetMenu(menuName = "Character/Job")]
public class Job_SC : ScriptableObject
{
    public string jobName;
    // l'échelon d'un métier est déterminé au moment de la création de personnage, comme c'est une valeur variable, elle ne fait pas partie du SO
    [ShowInInspector] public List<JobCraftableList> craftableObjects; // liste des éléments craftable, ils dépendent du métier et sont rangé en fonction de l'échelon du métier
    // ajouter la capacité passive du métier (probablement une classe compétence)
    [ShowInInspector] public List<CryptexRow_SC> jobCryptexRows;
}