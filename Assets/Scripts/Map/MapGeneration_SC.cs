using UnityEngine;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine.Events;


public class MapGeneration_SC : MonoBehaviour
{
    [HideInInspector] public UnityEvent reloadTile = new UnityEvent();    
    [HideInInspector] public UnityEvent colorTile = new UnityEvent();    
    public List<Region_SC> regions = new List<Region_SC>();
    public List<Biome_SO> biomesList = new List<Biome_SO>();
    

    [ShowInInspector]List<Zone_C> zoneList = new List<Zone_C>();
    List<Zone_C> tempZoneList = new List<Zone_C>();
    List<int> zoneIDs = new List<int>();    


    #region Lifetime
    private void Start()
    {
        SliceCycle();        
        BiomeCycle();
    }   

    #endregion

    #region ZoneSlicing

    [HideInInspector]
    public List<Tile_SC> nonSlicedTiles = new List<Tile_SC>();
    List<Tile_SC> originTiles = new List<Tile_SC>();

    List<Tile_SC> eligibleTiles = new List<Tile_SC>();

    void SliceCycle() //life cycle d'une découpe de carte en zone et region
    {
        Slice(); 
        colorZones();
        AssignRegionToZone();
    }  

    Tile_SC RandomOriginTile()
    {
        int rand = UnityEngine.Random.Range(0,nonSlicedTiles.Count);
        return nonSlicedTiles[rand];
    }

    void GetEligibleTiles(Tile_SC tile)
    {
        foreach (Tile_SC adjacent in tile.adjacentTiles)
        {
            if (!adjacent.isSliced && !eligibleTiles.Contains(adjacent))
            {
                eligibleTiles.Add(adjacent);
            }
        }
    }

    void Slice()
    {
        //clean des regions
        foreach(Region_SC region in regions)
        {
            region.regionInfo.zones.Clear();
        }

        //initialise les sécurités pour les boucles
        int fail1= 0;
        int fail2= 0;
        int fail3= 0;       
        zoneIDs.Clear();

        //tant qu'il reste des tuiles non assignées, on créer des zones
        while (nonSlicedTiles.Count > 0)
        {
            fail1++;
            if(fail1 > 200) {Debug.Log("Fail 1 triggered after 200 iteration");  break; }//sécurité sur la première boucle
            

            //créer une nouvelle zone et lui attribue un id unique
            Zone_C workingZone = new Zone_C();
            int zoneId = UnityEngine.Random.Range(0, 50000);

            fail2 = 0;

            //tant que l'id créé n'est pas unique on en créer un autre
            while (zoneIDs.Contains(zoneId))
            {
                fail2++;
                if (fail2 > 200) { Debug.Log("Fail 2 triggered after 200 iteration durant l'iteration : " + fail1 + " de fail1"); break; }
                zoneId = UnityEngine.Random.Range(0, 50000);
            }
            zoneIDs.Add(zoneId);
            workingZone.zoneID = zoneId;

            //selectionne une tuile d'origine pour la zone
            Tile_SC originTile = RandomOriginTile();
            originTile.isSliced = true;
            originTiles.Add(originTile);
            nonSlicedTiles.Remove(originTile);
            workingZone.origintile = originTile;
            workingZone.tilesList.Add(originTile);

            //définit la taillle de la zone entre 10 et 20
            int zoneMaxLenght = Random.Range(10, 21);

            //récupère les tuiles eligible pour l'accroissement de la zone
            eligibleTiles.Clear();
            GetEligibleTiles(originTile);

            fail3 = 0;
            //tant que la zone est trop petite et qu'il reste des tuiles éligibles ajoute des tuiles à la zone
            while (workingZone.tilesList.Count < zoneMaxLenght && eligibleTiles.Count > 0)
            {
                fail3++;
                if (fail3 > 200) { Debug.Log("Fail 3 triggered after 200 iteration durant l'iteration : " + fail1 + " de fail1"); break; }

                //selectionne la tuile suivante
                Tile_SC nextTile = new Tile_SC();
                (float[] TileChances, float sommeC) = TileChanceCalcs(workingZone);

                float randC = Random.Range(0f, sommeC);

                float sommeV = 0;
                for (int i = 0; i < TileChances.Length; i++)
                {
                    sommeV += TileChances[i];
                    if(randC <= sommeV)
                    {
                        nextTile = eligibleTiles[i];
                        break;
                    }
                }      


                nextTile.isSliced = true;
                nonSlicedTiles.Remove(nextTile);
                workingZone.tilesList.Add(nextTile);
                eligibleTiles.Remove(nextTile);
                GetEligibleTiles(nextTile);
            }

            //si la zone est top petite alors c'est de l'eau
            if(workingZone.tilesList.Count < 10)
            {
                workingZone.biomeType = biomesList[0];
                TerrainSelection(workingZone);
            }

            AssignZoneToTile(workingZone);
            zoneList.Add(workingZone);
        }
        Debug.Log("Nombre de zone: " + fail1);
    }

    void AssignZoneToTile(Zone_C zone)
    {
        foreach(Tile_SC tile in zone.tilesList)
        {
            tile.tileInfo.parentZoneID = zone.zoneID;
        }
    }

    private (float[], float )TileChanceCalcs(Zone_C workingZone)
    {
        //assigne au tuiles eligible des pourcentage de selection

        float[] alld = new float[eligibleTiles.Count];

        for (int i = 0; i < eligibleTiles.Count; i++)//calcul le d de chaque tuile
        {
            float d = 0;
            foreach (var voisineTile in eligibleTiles[i].adjacentTiles)
            {
                if (workingZone.tilesList.Contains(voisineTile))
                {
                    d++;
                }
            }
            alld[i] = d;
        }

        //calcul le D
        float D = 0;
        for (int i = 0; i < alld.Length; i++)
        {
            D += alld[i];
        }

        float E = eligibleTiles.Count;

        //calcul C pour chaque tuile
        float[] allC = new float[eligibleTiles.Count];
        float sommeC = 0;
        for (int i=0; i< eligibleTiles.Count; i++)
        {
            allC[i] = (Mathf.Pow(alld[i],valueExpo) / D * factorP) + ((1 - factorP) / E);
            sommeC += allC[i];            
        }

        return (allC, sommeC);
    }

    public float valueExpo = 10;

    void AssignRegionToZone()
    {
        //ranger les zones dans leurs regions associée
        foreach(Zone_C zone in zoneList)
        {
            float posX = zone.origintile.transform.position.x;
            float posY = zone.origintile.transform.position.y;

            if(posX > regions[1].regionInfo.XminYminCorner.x)//se situe dans la region Est
            {
                zone.parentRegion = regions[1];
                regions[1].regionInfo.zones.Add(zone);
                foreach(Tile_SC tile in zone.tilesList)
                {
                    tile.tileInfo.parentRegion = regions[1];
                }
                continue;
            }
            
            if(posX < regions[3].regionInfo.XmaxYmaxCorner.x)//se situe dans la region west
            {
                zone.parentRegion = regions[3];
                regions[3].regionInfo.zones.Add(zone);
                foreach (Tile_SC tile in zone.tilesList)
                {
                    tile.tileInfo.parentRegion = regions[3];
                }
                continue;
            }

            if (posY < regions[2].regionInfo.XmaxYmaxCorner.y)//se situe dans la region sud
            {
                zone.parentRegion = regions[2];
                regions[2].regionInfo.zones.Add(zone);
                foreach (Tile_SC tile in zone.tilesList)
                {
                    tile.tileInfo.parentRegion = regions[2];
                }
                continue;
            }

            //se situe dans la region nord
            zone.parentRegion = regions[0];
            regions[0].regionInfo.zones.Add(zone);
            foreach (Tile_SC tile in zone.tilesList)
            {
                tile.tileInfo.parentRegion = regions[0];
            }
        }

        zoneList.Clear();
    }

    #endregion

    #region Biome&TerrainAssignation
            
    void BiomeCycle() //cycle de vie de l'assignation des biomes et des terrains dans la génération de map (appel les méthodes etc...)
    {
        //lance la selection de biome pour chacune des regions
        foreach(Region_SC region in regions)
        {
            BiomeSelection(region);
        }
        //ColorTerrain();
    }

    void BiomeSelection(Region_SC region) //choisi un biome pour les zones d'une region donnée en paramètre
    {
        List<Zone_C> zones = new List<Zone_C>();
        zones.AddRange(region.regionInfo.zones);
        
        for(int i = 0; i < zones.Count; i++)
        {
            //si la zone à déja une assignation on passe à la tuile suivante
            if (zones[i].biomeType == biomesList[0]) { continue; }

            //génère un biome aléatoire
            Biome_SO randomBiome = biomesList[Random.Range(1, biomesList.Count)];

            //assigne le biome généré à la zone
            zones[i].biomeType = randomBiome;

            //lance l'assignation de terrain aux tuiles
            TerrainSelection(zones[i]);
        }
    }

    public void TerrainSelection(Zone_C zone)
    {
        foreach (Tile_SC tile in zone.tilesList)
        {
            //génère un terrain aléatoire
            Terrain_SO randomTerrain = zone.biomeType.biome.terrain[Random.Range(0, zone.biomeType.biome.terrain.Count)];

            //assigne le terrain généré à la tuile
            tile.tileInfo.terrain = randomTerrain;

            if (tile.tileInfo.terrain.isBlocking)
            {
                tile.blockingModel.SetActive(true);
            }
        }
    }
    #endregion

    #region Test
    public float factorP = 0.4f;
    

    void colorZones()//colore les zones pour les différencier les unes des autres
    {
        if(zoneList.Count > 0) {
            foreach (var zone in zoneList)
            {
                if (zone.tilesList.Count < 10)
                {
                    foreach (var tile in zone.tilesList)
                    {
                        tile.GetComponentInChildren<SpriteRenderer>().color = Color.blue;
                    }
                }
                else
                {
                    Color randColor = UnityEngine.Random.ColorHSV(0, 1, 0.4f, 0.6f, 0.5f, 1, 1, 1);
                    foreach (var tile in zone.tilesList)
                    {
                        tile.GetComponentInChildren<SpriteRenderer>().color = randColor;
                    }
                }
            }
            return;
        }
        foreach(var region in regions)
        {
            foreach (Zone_C zone in region.regionInfo.zones)
            {
                if (zone.tilesList.Count < 10)
                {
                    foreach (var tile in zone.tilesList)
                    {
                        tile.GetComponentInChildren<SpriteRenderer>().color = Color.blue;
                    }
                }
                else
                {
                    Color randColor = UnityEngine.Random.ColorHSV(0, 1, 0.4f, 0.6f, 0.5f, 1, 1, 1);
                    foreach (var tile in zone.tilesList)
                    {
                        tile.GetComponentInChildren<SpriteRenderer>().color = randColor;
                    }
                }
            }
        }
    }

    [HorizontalGroup("Split", 0.5f)]
    [Button(ButtonSizes.Large)]
    private void SliceZones()
    {
        reloadTile.Invoke();
        SliceCycle();
        BiomeCycle();
    }


    [Header("Test")]
    [ShowInInspector] int zoneMax = 35;
    [ShowInInspector] int maxIteration = 100;
    [VerticalGroup("Split/right")]
    [Button(ButtonSizes.Large), PropertyTooltip("Essaye de générer une map avec un nb de zone <= à zoneMax en un nb d'iteration égale à maxIteration")]
    private void TryUnderMax()
    {
        int failSafe = 0;
        tempZoneList.Clear();
        zoneList.Clear();
    
        do
        {
            failSafe++;
            if (failSafe > maxIteration) { Debug.Log("Could not slice for under " + zoneMax + ". Stopped after " + maxIteration + " try"); break; }
            reloadTile.Invoke();
            zoneList.Clear();
            Slice();

            if (tempZoneList.Count == 0)
            {
                tempZoneList.AddRange(zoneList);
            }

            if (zoneList.Count <= tempZoneList.Count)
            {
                tempZoneList.Clear();
                tempZoneList.AddRange(zoneList);
            }
        }
        while (zoneList.Count > zoneMax);

        zoneList.Clear();
        zoneList.AddRange(tempZoneList);


        Debug.Log("Chose a slicing at " + zoneList.Count + " zones");
        if (failSafe < maxIteration) { Debug.Log("Sliced succesfully after " + failSafe + " try"); }
        else //aucune itération n'a rempli les conditions on récupère les données de l'itération la plus petite 
        {
            foreach (var zone in zoneList)
            {
                AssignZoneToTile(zone);
            }
        }
        colorZones();
        AssignRegionToZone();
        BiomeCycle();
    }
    
    [HorizontalGroup("SplitC", 0.33f)]
    [Button(ButtonSizes.Large)]
    private void ColorZones()
    {
        colorZones();
    }

    [HorizontalGroup("SplitC", 0.33f)]
    [Button(ButtonSizes.Large)]
    private void ColorBiome()
    {
        foreach (Region_SC region in regions)
        {
            foreach (Zone_C zone in region.regionInfo.zones)
            {
                Color biomeColor = zone.biomeType.colorBiome;
                foreach (var tile in zone.tilesList)
                {
                    tile.GetComponentInChildren<SpriteRenderer>().color = biomeColor;
                }

            }
        }
    }

    [VerticalGroup("SplitC/right")]
    [Button(ButtonSizes.Large)]
    private void ColorTerrain()
    {
        colorTile.Invoke();
    }

    #endregion

}
