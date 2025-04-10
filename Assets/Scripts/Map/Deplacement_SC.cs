using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System;


public class Deplacement_SC : MonoBehaviour
{
    [SerializeField] public List<Character_SC> party = new List<Character_SC>();
    public float partySpeed;
    public float pathCost;
    public Tile_SC currentTile;
    public List<Tile_SC> currentPath = new List<Tile_SC>();
    public List<Tile_SC> validPath = new List<Tile_SC>();
    public List<Tile_SC> invalidPath = new List<Tile_SC>();
    public List<Tile_SC> totalPath = new List<Tile_SC>();
    public List<Tile_SC> pathToFollow = new List<Tile_SC>();
    public List<Tile_SC> waypointsList= new List<Tile_SC>();
    public bool moving = false;
    Tile_SC initialStart;

    public GameObject partyObject;

    [Header("Test")]
    public Tile_SC start;
    public Tile_SC end;
    public Color colorInvalid;
    public Color colorValid;
    public Color colorDepart;
    public Color colorDefaut;
    public float tileTraversalSpeed = 5f;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C)) { MovementCalcs(); }
        if (Input.GetKeyDown(KeyCode.V) && !moving)
        {
            var path = (waypointsList.Count>0) ? totalPath: currentPath;
            Move(path);
        }
    }

    public void Move(List<Tile_SC> path)
    {
        moving = true;
        initialStart = currentTile;
        TileValidity(path);
        pathToFollow.Clear();
        foreach (Tile_SC item in path)
        {
            pathToFollow.Add(item);
        }
        StartCoroutine(FollowPath());        
    }

    public IEnumerator FollowPath()
    {
        moving = true;
        //fait suivre à l'objet party le chemin determiné plus tôt par le patfinding
        for (int i = 0; i < pathToFollow.Count; i++)//boucle sur les tiles dans le path à suivre
        {
            Vector3 target = pathToFollow[i].transform.position;//récupère la position de la prochaine tuile
            while (Vector3.Distance(partyObject.transform.position, target) > 0.1f)
            {
                currentTile = pathToFollow[i];
                partyObject.transform.position = Vector3.MoveTowards(partyObject.transform.position, target, tileTraversalSpeed * Time.deltaTime);
                yield return null;
            }
        }        
        MoveEnd();
    }

    public void MoveEnd()
    {
        moving = false;
        currentTile = pathToFollow[pathToFollow.Count - 1];
        PathClear();
        Debug.Log("Déplacement terminé");
        totalPath.Clear();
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

    public void Pathfinding(Tile_SC destination)
    {
        Tile_SC start = (waypointsList.Count>0) ? waypointsList[waypointsList.Count-1] : currentTile;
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
            currentPath.Add(closestTile);
            testedTile = closestTile;
        }
        //arrivé à destination on lance le highlight des tuiles du path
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

    void TileValidity(List<Tile_SC> smallPath = null)
    {
        Debug.Log("TileValidity");
        invalidPath.Clear();
        validPath.Clear();

        if(smallPath != null)
        {
            for (int i = 0; i<smallPath.Count; i++)
            {
                totalPath.Add(smallPath[i]);
            }
        }

        //calcul le cout de déplacement et la validité du deplacement, ajoute la tuile testé dans les liste valide ou invalide en fonction
        foreach (var tile in totalPath)
        {
            pathCost += tile.tileInfo.terrain.crossingValue;
            if (pathCost > partySpeed)
            {
                //tuile trop loin elle ajouté a la liste des invalides pour differentiation de highlight
                invalidPath.Add(tile);
            }
            else
            {
                //tuile valide elle ajouté a la liste des valides pour differentiation de highlight
                validPath.Add(tile);
            }
        }
        TileHighlight();
    }

    private void PathClear()
    {
        if (initialStart != null)
        {
            initialStart.gameObject.GetComponentInChildren<SpriteRenderer>().color = colorDefaut;
        }        
        SwitchColor(currentPath, colorDefaut);
        validPath.Clear();
        invalidPath.Clear();
        currentPath.Clear();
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
            //print(tile.name);
        }
        SwitchColor(validPath, colorValid);

        if(invalidPath.Count > 0)
        {
            foreach (var tile in invalidPath)
            {
                //print(tile.name);                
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

    #region Waypoints

    public void CheckForWaypoints(Tile_SC waypoint)
    {
        if (waypointsList.Contains(waypoint))
        {
            RemoveWaypoint(waypoint);
            return;
        }
        PlaceWaypoint(waypoint);
    }

    public void PlaceWaypoint(Tile_SC waypoint)
    {
        waypointsList.Add(waypoint);
        foreach(var tile in currentPath)
        {
            totalPath.Add(tile);
        }
        waypoint.gameObject.GetComponentInChildren<SpriteRenderer>().color = colorDepart;
    }

    public void RemoveWaypoint(Tile_SC waypoint)
    {
        waypointsList.Remove(waypoint);
    }
    #endregion

}
