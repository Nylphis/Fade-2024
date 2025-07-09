using UnityEngine;

[CreateAssetMenu(fileName = "Landmark", menuName = "Map/Lieu")]

public class Landmark_SO : ScriptableObject
{
    [SerializeField]
    public Terrain_C terrainInfo;
    public Color landmarkColor;
    public Biome_SO biomeTypeRequirement;
}
