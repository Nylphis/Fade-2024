using UnityEngine;

[CreateAssetMenu(fileName = "Terrain", menuName = "Map/Terrain")]
public class Terrain_SO : ScriptableObject
{
    [SerializeField]
    public Terrain_C terrainInfo;
    public Color terrainColor;
    public bool isBlocking;
}