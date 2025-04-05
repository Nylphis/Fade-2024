using System.Collections.Generic;
using UnityEngine;

public class Identity_SC : MonoBehaviour
{
    public Species_SC.speciesType species;
    public List<Character_SC> characterFamily;
    public List<Character_SC> characterParents;
    public int age;
    public int level;
    public Appearance_SC physicalAppearance;
    public List<Feat_SC> characterFeat;
    public List<Color> identityPrimaryColor;
    public List<Color> identitySecondaryColor;
    public List<Sprite> identityPatern;
}