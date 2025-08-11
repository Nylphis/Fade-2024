using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ResolutionCard_SO", menuName = "Events/Resolution Card")]
public class ResolutionCard_SO : ScriptableObject
{
    public string descrition = "Description not defined";
    public string outcomeDescription = "Outcome description not defined";
    public List<ResolutionCard_SO> nextPossibleResolution = new List<ResolutionCard_SO>();

    public EventInfo_SC.resolutionType_enum resolutionType = 0;
}
