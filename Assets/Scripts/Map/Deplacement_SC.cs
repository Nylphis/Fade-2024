using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System;
using Sirenix.OdinInspector;
using Unity.VisualScripting;


public class Deplacement_SC : MonoBehaviour
{
    [SerializeField] public List<Character_SC> party = new List<Character_SC>();
    public float partySpeed;
    public float pathCost;
    public Tile_SC currentTile;
    public List<Tile_SC> totalPath = new List<Tile_SC>();
    public List<Tile_SC> validPath = new List<Tile_SC>();
    public List<Tile_SC> invalidPath = new List<Tile_SC>();

    [Header("Test")]
    public Tile_SC start;
    public Tile_SC end;
    public Color colorInvalid;
    public Color colorValid;
    public Color colorDepart;
    public Color colorDefaut;
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            Pathfinding(end, start);
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            MovementCalcs();
        }        
    }

    public void Move()
    {

    }

    public void MovementCalcs()
    {
        Debug.Log("MovementCalcs");
        partySpeed = 0;
        foreach (Character_SC character in party)
        {
            if (character.endurance > character.speed)
            {
                partySpeed += character.speed;
            }
            else
            {
                partySpeed += character.endurance;
            }
        }
        partySpeed = partySpeed / party.Count;
    }

    public void Pathfinding(Tile_SC destination, Tile_SC start)
    {
        PathClear();//clean le précédent pathfinding

        int failsafe = 100;
        Tile_SC testedTile = start;       


        while (testedTile != destination)
        {
            failsafe--;
            if (failsafe < 0)
            {
                Debug.Log("Sortie de boucle via failsafe");
                break;
            }

            //la tuile testé n'est pas celle de destination
            Tile_SC closestTile = ClosestTile(destination, testedTile.adjacentTiles);
            TileValidity(closestTile);
            testedTile = closestTile;
        }
        //arrivé à destination on lance le highlight des tuiles du path
        TileHighlight();
    }


    Tile_SC ClosestTile(Tile_SC destination, List<Tile_SC> tilePool)
    {
        Debug.Log("ClosestTile");
        //récupère la tuile la plus proche de la tuile destination dans une liste de tuile donné
        Tile_SC closestTile = tilePool[0];
        float shortestDistance = 1000000f;
        foreach (Tile_SC testedTile in tilePool)
        {
            float testedDistance = Vector3.Distance(testedTile.transform.position, destination.transform.position);
            if (testedDistance < shortestDistance)
            {
                shortestDistance = testedDistance;
                closestTile = testedTile;
            }
        }
        return closestTile;
    }

    void TileValidity(Tile_SC testedTile)
    {
        Debug.Log("TileValidity");
        //calcul le cout de déplacement et la validité du deplacement, ajoute la tuile testé dans les liste valide ou invalide en fonction
        pathCost += testedTile.tileInfo.terrain.crossingValue;
        totalPath.Add(testedTile);
        if (pathCost > partySpeed)
        {
            //tuile trop loin elle ajouté a la liste des invalides pour differentiation de highlight
            invalidPath.Add(testedTile);
        }
        else
        {
            //tuile valide elle ajouté a la liste des valides pour differentiation de highlight
            validPath.Add(testedTile);
        }
    }
    private void PathClear()
    {
        SwitchColor(totalPath, colorDefaut);
        validPath.Clear();
        invalidPath.Clear();
        totalPath.Clear();
        pathCost = 0;
    }

    void TileHighlight()
    {
        Debug.Log("TileHighlight");
        //change de la bonne couleur les tuile valides et invalides
        print("Tuile valide :");

        currentTile.gameObject.GetComponentInChildren<SpriteRenderer>().color = colorDepart;
        foreach (Tile_SC tile in validPath)
        {
            print(tile.name);
        }
        SwitchColor(validPath, colorValid);

        if(invalidPath.Count > 0)
        {
            foreach (var tile in invalidPath)
            {
                print(tile.name);                
            }
            SwitchColor(invalidPath, colorInvalid);
        }
    }

    void SwitchColor(List<Tile_SC> path, Color coulor)
    {        
        foreach (Tile_SC tile in path)
        {
            tile.gameObject.GetComponentInChildren<SpriteRenderer>().color = coulor;
        }
    }
    
}
