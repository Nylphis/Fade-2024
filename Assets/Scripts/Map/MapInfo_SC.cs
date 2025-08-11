using UnityEngine;
using System.Collections.Generic;
using System;

// Sert au stockage des informations necessaire a l'utilisation et au rangement des elements "tuiles" de la carte        
public class MapInfo_SC : MonoBehaviour 
{
}

[Serializable]
public class Region_C
{
    public enum regionType_enum
    {
        None = 0, North = 1, South = 2, East = 3, West = 4
    }

    public regionType_enum regionType;

    public List<Zone_C> zones = new List<Zone_C>();

    public Vector2 XminYminCorner;
    public Vector2 XmaxYmaxCorner;

    public List<Biome_C.biomeType_enum> biomeList = new List<Biome_C.biomeType_enum> ();

    public int maxLandmarkCount = 5;
    public int currentLandmarkCount = 0;
    public List<Landmark_SO> historicLandmarkList = new List<Landmark_SO>();
    public List<Landmark_SO> recuringLandmarkList = new List<Landmark_SO>();
    public List<Climat_C> climatList = new List<Climat_C>();
    
}

[Serializable]
public class Zone_C
{
    public Region_SC parentRegion;
    public int zoneID;
    public Biome_SO biomeType;
    public Tile_SC origintile;
    public List<Tile_SC> tilesList = new List<Tile_SC>();
    public bool hasLandmark = false;
}

[Serializable]
public class Tile_C
{
    public int tileID;
    public Region_SC parentRegion;
    public int parentZoneID;
    public bool isLandmark;
    public Terrain_SO terrain;
    public Landmark_SO landmark;
    public Labels_C labels;
}

[Serializable]
public class Terrain_C
{
    public enum terrainType_enum
    {
        None = 0, Grove = 1, Hill = 2, Peak = 3, Dunes = 4, Field = 5, Historic_Landmark = 6, Recuring_Landmark = 7
    }
    public terrainType_enum terrainType;
    public float dangerValue;
    public float crossingValue;

    public List<Ressource> baseRessources = new List<Ressource>();
    public List<Ressource> terrainRessources = new List<Ressource>();
    public List<Edible> terrainFood = new List<Edible>();
}

[Serializable]
public class Biome_C
{
    public enum biomeType_enum
    {
        None = 0, Forest = 1, Hills = 2, Mountain = 3, Desert = 4, Plains = 5
    }

    public biomeType_enum biomeType;
    public List<Terrain_SO> terrain;
}

[Serializable]
public class Climat_C { }

[Serializable]
public class Labels_C
{
    public List<Region_C.regionType_enum> regionType;
    public List<Biome_C.biomeType_enum> biomeType;
    public List<Terrain_C.terrainType_enum> terrainType;
}

