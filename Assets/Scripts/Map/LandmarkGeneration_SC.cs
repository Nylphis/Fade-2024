using Sirenix.OdinInspector;
using System.Collections.Generic;
using System.Globalization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

public class LandmarkGeneration_SC : MonoBehaviour
{
    //génére les lieux (landmark) et les place sur la map,
    [HideInInspector] public UnityEvent colorLandmarkTile = new UnityEvent();
    [HideInInspector] public UnityEvent reloadLandmarkTile = new UnityEvent();
    MapGeneration_SC mapGeneration;
    public List<Terrain_SO> historicLandmarks = new List<Terrain_SO>();

    #region Lifetime
    private void Start()
    {
        mapGeneration = GetComponent<MapGeneration_SC>();
    }

    #endregion

    #region Historic landmarks

    public void HistoricCycle()
    {
        PlantHistoricLandmark(mapGeneration.regions[0]);
        PlantHistoricLandmark(mapGeneration.regions[1]);
        PlantHistoricLandmark(mapGeneration.regions[2]);
        PlantHistoricLandmark(mapGeneration.regions[3]);
    }

    public void PlantHistoricLandmark(Region_SC region)//place les lieux historiques de la region dans des zones adequates
    {
        Debug.Log("Planting historic landmark for " + region.name);
        region.regionInfo.currentLandmarkCount = 0;

        List<Zone_C> goodZones = new List<Zone_C>();

        foreach (Landmark_SO landmark in region.regionInfo.historicLandmarkList)//parcourt les lieux histo de la region
        {
            goodZones.Clear();
            foreach (Zone_C zone in region.regionInfo.zones)//parcourt les zones de la region et conserve les zones éligibles (qui n'a pas de landmark et soit du bon biome)
            {
                if (!zone.hasLandmark && zone.biomeType == landmark.biomeTypeRequirement)
                {
                    goodZones.Add(zone);
                }
            }
            Zone_C selectedZone;
            if (goodZones.Count <= 0)
            {
                selectedZone = OverwriteZoneBiome(region, landmark);
            }
            else
            {
                selectedZone = goodZones[Random.Range(0, goodZones.Count)];
                selectedZone.hasLandmark = true;
            }
            Tile_SC randomTile = GetRandomTile(selectedZone);
            randomTile.tileInfo.isLandmark = true;
            randomTile.tileInfo.landmark = landmark;
            region.regionInfo.currentLandmarkCount++;
        }
    }

    Zone_C OverwriteZoneBiome(Region_SC region, Landmark_SO landmark)//écrase le biome d'une région sans lieu en l'absence de zone éligible
    {
        //récupère les zones qui n'ont pas de landmark
        List<Zone_C> goodZones = new List<Zone_C>();
        foreach(Zone_C zone in region.regionInfo.zones)
        {
            if(!zone.hasLandmark && zone.biomeType.biome.biomeType != Biome_C.biomeType_enum.None)
            {
                goodZones.Add(zone);
            }
        }

        Zone_C selectedZone = goodZones[Random.Range(0, goodZones.Count)];
        int i;
        for(i = 0; i < region.regionInfo.zones.Count; i++)
        {
            if (region.regionInfo.zones[i].zoneID == selectedZone.zoneID) { break; }
        }
        region.regionInfo.zones[i].biomeType = landmark.biomeTypeRequirement;
        Debug.Log("Overwrite zone " + region.regionInfo.zones[i].zoneID + " biome with " + landmark.biomeTypeRequirement.name);
        mapGeneration.TerrainSelection(region.regionInfo.zones[i]);
        return region.regionInfo.zones[i];
    }

    void ClearZone(Region_SC region)
    {
        foreach(Zone_C zone in region.regionInfo.zones)
        {
            zone.hasLandmark = false;
        }
    }

    #endregion

    #region Recuring landmarks

    void RecuringCycle()
    {
        PlantRecuringLandmarks(mapGeneration.regions[0]);
        PlantRecuringLandmarks(mapGeneration.regions[1]);
        PlantRecuringLandmarks(mapGeneration.regions[2]);
        PlantRecuringLandmarks(mapGeneration.regions[3]);
    }

    void PlantRecuringLandmarks(Region_SC region)
    {
        Debug.Log("Planting recuring landmark for " + region.name);
        List<Landmark_SO> landmarksList = TrimLandmarks(region);
        
        List<Zone_C> zones = new List<Zone_C>();
        zones.AddRange(region.regionInfo.zones);;//sauvegarde la liste de zone de la region

        //construit une liste de zone éligible
        List<Zone_C> zonesToTest = region.regionInfo.zones;
        while(landmarksList.Count > 0 && region.regionInfo.maxLandmarkCount > region.regionInfo.currentLandmarkCount)
        {
            //récupère un landmark aléatoire
            int randomI = Random.Range(0, landmarksList.Count);
            Landmark_SO landmark = landmarksList[randomI];

            while(zonesToTest.Count > 0)//tant qu'il reste des zones à tester
            {
                int randomJ = Random.Range(0, zonesToTest.Count);
                if (!zonesToTest[randomJ].hasLandmark && zonesToTest[randomJ].biomeType == landmark.biomeTypeRequirement )//la zone tirée est éligible le lieu est placé
                {
                    Tile_SC randomTile = GetRandomTile(zonesToTest[randomJ]);
                    randomTile.tileInfo.isLandmark = true;
                    randomTile.tileInfo.landmark = landmark;
                    region.regionInfo.currentLandmarkCount++;
                                        
                    foreach(Zone_C zone in zonesToTest)//parcourt les listes de zones pour enregistrer la pose de lieu dans la zone
                    {
                        foreach(Zone_C zoneO in zones)
                        {
                            if(zone.zoneID == zoneO.zoneID)
                            {
                                zoneO.hasLandmark = true;
                                break;
                            }
                        }
                    }

                    zonesToTest.RemoveAt(randomJ);
                    break;
                }
                else//la zone n'est pas éligible la zone est retirée
                {
                    zonesToTest.RemoveAt(randomJ);
                }
            }
            zonesToTest.Clear();
            zonesToTest.AddRange(zones);
            landmarksList.Remove(landmark);
        }
    }


   List<Landmark_SO> TrimLandmarks(Region_SC region)//retire les landmarks qui ne peuvent pas être placé dans la region faute de biome adequat
    {
        List<Biome_SO> biomeInRegion = new List<Biome_SO>();

        foreach(Zone_C zone in region.regionInfo.zones )
        {
            if(!biomeInRegion.Contains(zone.biomeType))
            {
                biomeInRegion.Add(zone.biomeType);
            }
        }

        List<Landmark_SO> cleanedList = new List<Landmark_SO>();

        foreach(Landmark_SO landmark in region.regionInfo.recuringLandmarkList)
        {
            if (biomeInRegion.Contains(landmark.biomeTypeRequirement))
            {
                cleanedList.Add(landmark);
            }
        }

        return cleanedList;
    }

    #endregion

    Tile_SC GetRandomTile(Zone_C zone)//la tuile ne doit pas être frontalière
    {
        Debug.Log("Selected zone is " + zone.zoneID);

        Tile_SC selectedTile = null;

        List<Tile_SC> goodTiles = new List<Tile_SC>();

        foreach (Tile_SC tile in zone.tilesList)//parcourt les tuiles de la zone
        {
            goodTiles.Add(tile);
            foreach (Tile_SC voisine in tile.adjacentTiles)//parcourt les voisines
            {
                if (voisine.tileInfo.parentZoneID != tile.tileInfo.parentZoneID)//si la voisine n'appartient pas à la même zone la tuile est retiré des bonnes tuile 
                {
                    goodTiles.Remove(tile);
                    break;
                }
            }
        }

        if (goodTiles.Count > 0)
        {
            selectedTile = goodTiles[Random.Range(0, goodTiles.Count)];
        }
        else
        {
            Debug.Log("No good tiles for zone " + zone.zoneID);
            selectedTile = zone.tilesList[Random.Range(0, zone.tilesList.Count)];
        }

        Debug.Log("Tile selected is " + selectedTile.name);
        return selectedTile;
    }


    #region Test
    [HorizontalGroup("Split", 0.5f)]
    [Button(ButtonSizes.Large)]
    private void PlantLandmarksButton()
    {        
        ClearZone(mapGeneration.regions[0]);
        ClearZone(mapGeneration.regions[1]);
        ClearZone(mapGeneration.regions[2]);
        ClearZone(mapGeneration.regions[3]);
        reloadLandmarkTile.Invoke();
        HistoricCycle();
        RecuringCycle();
    }

    [VerticalGroup("Split/right")]
    [Button(ButtonSizes.Large)]
    private void VisualizeLandmark()
    {
        colorLandmarkTile.Invoke();
    }
    #endregion
}