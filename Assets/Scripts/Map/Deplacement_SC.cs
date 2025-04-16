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

    
    public List<Tile_SC> finalPath= new List<Tile_SC>();
    public List<Tile_SC> storedPaths= new List<Tile_SC>();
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
        PathValidity(path);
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
        PathClearOld();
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

    //pathfinding reçoit une tuile de départ et une tuile d'arrivée elle retourne ensuite une liste de tuile constituant le chemin calculé
    public List<Tile_SC> Pathfinding(Tile_SC start, Tile_SC destination)
    {
        int failsafe = 100;
        Tile_SC testedTile = start;
        List<Tile_SC>  testedPath = new List<Tile_SC>();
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
            testedPath.Add(closestTile);
            testedTile = closestTile;
        }
        //arrivé à destination on retourne le chemin
        return testedPath;
    }

    //récupère la tuile la plus proche de la tuile destination dans une liste de tuile donné 
    Tile_SC ClosestTile(Tile_SC destination, List<Tile_SC> tilePool)
    {
        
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

    //construit le chemin final, en prennant en compte les waypoints (appelée à l'ajout et au retrait d'un waypoint)
    void BuildStoredPath()
    {
        //parcourt la liste des waypoints (pathfinding ne prends pas en compte la première tuile du chemin
        //faire une succession de pathfind en commençant par la "currentTile"

        PathClear(storedPaths);
        Tile_SC lastWaypoint = currentTile;
        foreach (Tile_SC waypoint in waypointsList)
        {
            List<Tile_SC> newPath = Pathfinding(lastWaypoint, waypoint);
            for(int i = 0; i < newPath.Count; i++)
            {
                storedPaths.Add(newPath[i]);
            }
        }
    }

    //pathfind le dernier morceau de chemin, construit le chemin final (waypoint compris) puis lance le highlight (appelé par les tuiles survolées)
    public void BuildFinalPath(Tile_SC overedTile)
    {
        //calcul le chemin entre le dernier waypoint et la tuile donné en paramètre
        PathClear(finalPath);
        Tile_SC lastWaypoint = currentTile;
        if (waypointsList.Count > 0)
        {
            lastWaypoint = waypointsList[waypointsList.Count - 1];
        }
        List<Tile_SC> overedPath = Pathfinding(lastWaypoint, overedTile);

        for(int i = 0;i< storedPaths.Count;i++)//ajoute les tuiles liés au chemin des waypoints
        {
            finalPath.Add(storedPaths[i]);
        }

        for(int i = 0;i< overedPath.Count; i++)//ajoute le morceaux de chemin entre le dernier waypoint et la overed tile
        {
            finalPath[i] = overedPath[i];
        }

        PathValidity(finalPath);
    }

    void PathValidity(List<Tile_SC> pathToValidate= null)
    {
        PathClear(invalidPath);
        PathClear(validPath);

        //calcul le cout de déplacement et la validité du deplacement, ajoute la tuile testé dans les liste valide ou invalide en fonction
        foreach (var tile in pathToValidate)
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
        PathHighlight(finalPath);
    }

    private void PathClearOld()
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

    void PathClear(List<Tile_SC> pathToClear)
    {
        SwitchColor(pathToClear, colorDefaut);
        pathToClear.Clear();
    }

    void PathHighlight(List<Tile_SC> pathToHighlight)
    {
        //Change la couleur de la tuile de départ
        currentTile.gameObject.GetComponentInChildren<SpriteRenderer>().color = colorDepart;

        //change de la bonne couleur les tuile valides
        SwitchColor(validPath, colorValid);

        //change de la bonne couleur les tuile invalides
        if(invalidPath.Count > 0)
        {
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
            BuildStoredPath();
            return;
        }
        PlaceWaypoint(waypoint);
        BuildStoredPath();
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
