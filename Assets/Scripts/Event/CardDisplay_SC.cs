using TMPro;
using UnityEngine;
using Sirenix.OdinInspector;
using System.Collections;
using UnityEngine.UI;

public class CardDisplay_SC : MonoBehaviour
{
    [BoxGroup("UI dependencies")]
    public TextMeshProUGUI title;
    [BoxGroup("UI dependencies")]
    public TextMeshProUGUI description;
    [BoxGroup("UI dependencies")]
    public EventManager_SC eventManager;

    [BoxGroup("Content")]
    public string titleText;
    [BoxGroup("Content")]
    public string descriptionText;
    [BoxGroup("Content")]
    public ResolutionCard_C card;

    private void Start()
    {
        eventManager = FindAnyObjectByType<EventManager_SC>();
        GetComponent<Button>().onClick.AddListener(OnClick);
        InvokeRepeating("DisplayCard", 0, 0.1f);
    }

    public void DisplayCard()
    {
        title.text = card.cardName;
        description.text = card.descrition;
    }

    public void OnClick()
    {
        eventManager.UseCard(card.cardName);
    }
}
