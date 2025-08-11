using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Event_SO", menuName = "Events/Event")]
public class Event_SO : ScriptableObject
{    
    public List<Situation_C> situations = new List<Situation_C>();
}
