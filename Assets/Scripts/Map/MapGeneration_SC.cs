using UnityEngine;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine.Events;




public class MapGeneration_SC : MonoBehaviour
{
    [HideInInspector]
    public UnityEvent reloadTile = new UnityEvent();
    
    [ShowInInspector]
    List<Zone_C> zoneList = new List<Zone_C>();
    List<Zone_C> tempZoneList = new List<Zone_C>();
    List<int> zoneIDs = new List<int>();

    #region Lifetime
    private void Start()
    {
        Slice();
        colorZones();
    }   

    #endregion


    #region ZoneSlicing

    [HideInInspector]
    public List<Tile_SC> nonSlicedTiles = new List<Tile_SC>();
    List<Tile_SC> originTiles = new List<Tile_SC>();

    List<Tile_SC> eligibleTiles = new List<Tile_SC>();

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
        int fail1= 0;
        int fail2 =0;
        int fail3 =0;       
        zoneIDs.Clear();
        //tant qu'il reste des tuiles non assignées, on créer des zones
        while (nonSlicedTiles.Count > 0)
        {
            fail1++;
            if(fail1 > 200) {Debug.Log("Fail 1 triggered after 200 iteration");  break; }
            //Debug.Log("Slice iteration: " + fail1);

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
            int zoneMaxLenght = UnityEngine.Random.Range(10, 21);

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

            zoneList.Add(workingZone);
        }
        Debug.Log("Nombre de zone: " + fail1);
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
    #endregion

    #region Test
    public float factorP = 0.4f;

    void colorZones()
    {
        foreach (var zone in zoneList)
        {
            if (zone.tilesList.Count < 10)
            {
                foreach(var tile in zone.tilesList)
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

    [HorizontalGroup("Split", 0.5f)]
    [Button(ButtonSizes.Large)]
    private void SliceZonesButton()
    {
        reloadTile.Invoke();
        Slice();
        colorZones();
    }

    [VerticalGroup("Split/right")]
    [Button(ButtonSizes.Large)]
    private void ColorZonesButton()
    {
        colorZones();
    }

    
    [ShowInInspector] int zoneMax = 50;
    [ShowInInspector] int maxIteration = 100;
    [Button(ButtonSizes.Large)]
    private void TryUnderMaxButton()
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
        colorZones();
    }
    #endregion

}
