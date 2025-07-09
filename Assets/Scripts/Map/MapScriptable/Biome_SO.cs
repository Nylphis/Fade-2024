using UnityEngine;

[CreateAssetMenu(fileName = "Biome", menuName = "Map/Biome")]
public class Biome_SO : ScriptableObject
{
    [SerializeField]
    public Biome_C biome;
    public Color colorBiome;
}