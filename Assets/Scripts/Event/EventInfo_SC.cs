using System;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;

public class EventInfo_SC : MonoBehaviour
{
    public enum resolutionType_enum
    {
        None = 0, classic = 1, situational= 2, roll = 3, item = 4
    }
}

[Serializable]
public class Situation_C
{
    public string situationName;
    public string initialText;

    /*
    [FoldoutGroup("Replace",expanded: false)]
    [Space(15),Tooltip("Chaque entrée de la liste est le regroupement des triggers necessaire pour la ligne de 'dialogue' correspondante. Les triggers d'index X remplaceront initialText par la ligne X.")]
    public List<ConditionTrigger_C> replaceTriggers = new List<ConditionTrigger_C>(); 
    [FoldoutGroup("Replace")]
    public List<string> replaceText = new List<string>();
    */

    [FoldoutGroup("Required triggers")]
    [PropertyTooltip("Considérez chaque entrée de ce groupe comme séparées par un OU. Il suffit qu'une de ces entrée soit vrai pour que la situation se déclenche.")]
    public List<ConditionTrigger_C> conditions = new List<ConditionTrigger_C>();

    [FoldoutGroup("Optionnal")]
    [Space(15),Tooltip("Chaque entrée de la liste est le regroupement des triggers necessaire pour la ligne de 'dialogue' correspondante. Les triggers index X ajouteront à initialText la ligne X.")]
    public List<ConditionTrigger_C> optionnalTriggers = new List<ConditionTrigger_C>();
    [FoldoutGroup("Optionnal")]
    public List<string> optionalText = new List<string>();

    [FoldoutGroup("Resolution")]
    [Space(15)]
    public List<ResolutionCard_C> specificCard = new List<ResolutionCard_C>();
}

[Serializable]
public class ConditionTrigger_C 
{
    [PropertyTooltip("Considérez chaque entrée de ce groupe comme séparer par un ET. Tout les mots clés doivent être présent pour déclencher cette situation.")]
    public List<string> conditionTriggers;
}

[Serializable]
public class ResolutionCard_C
{
    public string cardName = "Name not defined";
    public string descrition = "Description not defined";

    public List<string> triggersGenerated = new List<string>();

    public List<string> triggersRequired= new List<string>();
}