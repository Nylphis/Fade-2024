using Sirenix.OdinInspector;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EventManager_SC : MonoBehaviour
{

    [FoldoutGroup("UI dependencies")]
    public TextMeshProUGUI mainDescription;
    [FoldoutGroup("UI dependencies")]
    public GameObject resolutionHandler;

    [Space]
    [FoldoutGroup("Event handle")]
    public List<string> tags = new List<string>();
    [FoldoutGroup("Event handle")]
    public int currentSituation = 0;
    [FoldoutGroup("Event handle")]
    public Event_SO loadedEvent;


    public void Start()
    {
        LoadEvent();
    }
    public void LoadEvent()
    {
        LoadSituation(0);
        CheckSituationTags();
        CheckResolutionTags();
        CheckOptionalTags();
    }

    [FoldoutGroup("Tests")]
    [TitleGroup("Tests/Checks")]
    [ButtonGroup("Tests/Checks/Buttons")]
    [Button(ButtonSizes.Large)]
    public void CheckSituationTags()
    {
        print("check situation");

        List<Situation_C> eventSituations = loadedEvent.situations;

        //parcours chaque situation pour en tester les condition de déclenchement
        for (int i = 0; i < eventSituations.Count; i++)
        {
            //sauter la situation actuelle
            if (i == currentSituation)
            {
                continue;
            }

            bool validCondtion = false;
            //parcours les groupes de condition de la situation testée
            for (int j = 0; j < eventSituations[i].conditions.Count; j++)
            {
                ConditionTrigger_C conditionGroup = eventSituations[i].conditions[j];
                validCondtion = false;

                //parcours les conditions du groupe de condition testé de la situation testée
                for (int k = 0; k < conditionGroup.conditionTriggers.Count; k++)
                {
                    string trigger = conditionGroup.conditionTriggers[k];
                    validCondtion = tags.Contains(trigger);
                    //si une des conditions du groupe n'est pas vérifiée alors tout le groupe est invalidé
                    if (!tags.Contains(trigger))
                    {
                        break;
                    }
                }

                if (validCondtion)
                {
                    print("Les conditions " + j + " de la situation " + i + " sont vérifiées. Lancement de la situation : " + eventSituations[i].situationName);
                    currentSituation = i;
                    LoadSituation(currentSituation);
                    return;
                }
            }

        }
        print("Aucune condition de situation validée. Aucun lancement de situation");
    }

    [ButtonGroup("Tests/Checks/Buttons")]
    public void CheckResolutionTags()
    {
        print("check resolution");
        //désactive les cartes pour réactiver les cartes valides plus tard
        for (int l = 0; l < resolutionHandler.transform.childCount; l++)
        {
            resolutionHandler.transform.GetChild(l).gameObject.SetActive(false);
        }

        int i = 0;
        //parcours les cartes de resolution et affiche les cartes valides
        foreach (ResolutionCard_C card in loadedEvent.situations[currentSituation].specificCard)
        {
            bool isValid = true;
            foreach (string tag in card.triggersRequired)
            {
                if (!tags.Contains(tag))
                {
                    isValid = false;
                    break;
                }
            }
            if (isValid)
            {
                LoadCard(i, card);
                i++;
            }
        }
    }

    public void CheckOptionalTags()
    {
        print("check optionals");

        Situation_C situation = loadedEvent.situations[currentSituation];
        string finalText = situation.initialText;
        for (int i = 0; i< situation.optionnalTriggers.Count; i++)
        {
            ConditionTrigger_C option = situation.optionnalTriggers[i];

            for (int t = 0; t < option.conditionTriggers.Count; t++)
            {
                if (tags.Contains(option.conditionTriggers[t]))
                {
                    finalText += "\n" + situation.optionalText[i];
                }
                else
                {
                    Debug.Log("L'equipe n'a pas le tag " + option.conditionTriggers[t] + "de la situation " + situation.situationName);
                }
            }
        }
        mainDescription.text = finalText;
    }

    public void LoadSituation(int situationID)
    {
        Situation_C situation = loadedEvent.situations[situationID];
    }


    public void UseCard(ResolutionCard_C card)
    {
        Debug.LogWarning("Click");
        foreach (string tag in card.triggersGenerated)
        {
            tags.Add(tag);
        }

        CheckSituationTags();
        CheckResolutionTags();
        CheckOptionalTags();
    }

    void LoadCard(int cardID, ResolutionCard_C card)
    {
        GameObject cardObject = resolutionHandler.transform.GetChild(cardID).gameObject;
        cardObject.SetActive(true);
        cardObject.GetComponent<CardDisplay_SC>().card = card;
    }
}
