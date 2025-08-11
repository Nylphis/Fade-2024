using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;


public class Deplacement_SC : MonoBehaviour
{
    [SerializeField] public List<Character_SC> party = new List<Character_SC>();
    public float partySpeed;
    public float pathCost;
    public Tile_SC currentTile;

    [HideInInspector] public List<Tile_SC> validPath = new List<Tile_SC>();
    [HideInInspector] public List<Tile_SC> invalidPath = new List<Tile_SC>();
    [HideInInspector] public List<Tile_SC> pathToFollow = new List<Tile_SC>();
    [HideInInspector] public List<Tile_SC> foundPath = new List<Tile_SC>();
    [HideInInspector] public List<Tile_SC> finalPath= new List<Tile_SC>();
    [HideInInspector] public List<Tile_SC> storedPaths= new List<Tile_SC>();
    [HideInInspector] public List<Tile_SC> waypointsList= new List<Tile_SC>();
    List<Tile_SC> overedPath = new List<Tile_SC>();
    
    [Space]
    public bool moving = false;
    public GameObject partyObject;

    Tile_SC initialStart;

    [Header("Test")]
    public Tile_SC start;
    public Tile_SC end;
    public Color colorInvalid;
    public Color colorValid;
    public Color colorDepart;    
    public float tileTraversalSpeed = 5f;

    [HideInInspector] public UnityEvent onNewTile = new UnityEvent();

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C)) { MovementCalcs(); }
        if (Input.GetKeyDown(KeyCode.V) && !moving)
        {            
            Move(finalPath);
        }
    }

    public void Move(List<Tile_SC> path)
    {
        moving = true;
        initialStart = currentTile;
        PathValidity(path);
        pathToFollow.Clear();
        foreach (Tile_SC item in validPath)
        {
            pathToFollow.Add(item);
        }
        StartCoroutine(FollowPath());        
    }

    public IEnumerator FollowPath()
    {
        moving = true;
        //fait suivre � l'objet party le chemin determin� plus t�t par le patfinding
        for (int i = 0; i < pathToFollow.Count; i++)//boucle sur les tiles dans le path � suivre
        {
            Vector3 target = pathToFollow[i].transform.position;//r�cup�re la position de la prochaine tuile
            while (Vector3.Distance(partyObject.transform.position, target) > 0.01f)
            {
                currentTile = pathToFollow[i];
                partyObject.transform.position = Vector3.MoveTowards(partyObject.transform.position, target, tileTraversalSpeed * Time.deltaTime);
                yield return null;
            }
            onNewTile.Invoke();//l'equipe est sur une nouvelle tuile trigger un evenement pour que d'autre choses se d�clenchent
        }        
        MoveEnd();
    }

    public void MoveEnd()
    {
        moving = false;
        currentTile = pathToFollow[pathToFollow.Count - 1];
        Debug.Log("D�placement termin�");
        initialStart.highlightedSprite.gameObject.SetActive(false);
        waypointsList.Clear();
        PathClear(finalPath);
        BuildStoredPath();
    }

    public void MovementCalcs()
    {
        Debug.Log("MovementCalcs");
        partySpeed = 0;
        foreach (Character_SC character in party)
        {
            if (character.actualEndurance > character.actualSpeed)
            {
                partySpeed += character.actualSpeed;
            }
            else
            {
                partySpeed += character.actualEndurance;
            }
        }
        partySpeed = partySpeed / party.Count;
    }

    //pathfinding re�oit une tuile de d�part et une tuile d'arriv�e elle retourne ensuite une liste de tuile constituant le chemin calcul�
    public void Pathfinding(Tile_SC start, Tile_SC destination)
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

            //la tuile test� n'est pas celle de destination
            Tile_SC closestTile = ClosestTile(destination, testedTile.adjacentTiles);
            testedPath.Add(closestTile);
            testedTile = closestTile;
        }
        //arriv� � destination on retourne le chemin
        foundPath = testedPath;
    }

    //r�cup�re la tuile la plus proche de la tuile destination dans une liste de tuile donn� 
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

    //construit le chemin final, en prennant en compte les waypoints (appel�e � l'ajout et au retrait d'un waypoint)
    void BuildStoredPath()
    {
        //parcourt la liste des waypoints (pathfinding ne prends pas en compte la premi�re tuile du chemin
        //faire une succession de pathfind en commen�ant par la "currentTile"

        PathClear(storedPaths);
        Tile_SC lastWaypoint = currentTile;
        foreach (Tile_SC waypoint in waypointsList)
        {
            Pathfinding(lastWaypoint, waypoint);
            for(int i = 0; i < foundPath.Count; i++)
            {
                storedPaths.Add(foundPath[i]);
            }
            lastWaypoint = waypoint;
        }
    }

    //pathfind le dernier morceau de chemin, construit le chemin final (waypoint compris) puis lance le highlight (appel� par les tuiles survol�es)
    public void BuildFinalPath(Tile_SC overedTile)
    {
        //calcul le chemin entre le dernier waypoint et la tuile donn� en param�tre
        PathClear(finalPath);
        Tile_SC lastWaypoint = currentTile;
        if (waypointsList.Count > 0)
        {
            lastWaypoint = waypointsList[waypointsList.Count - 1];
        }
        
        Pathfinding(lastWaypoint, overedTile);
        PathClear(overedPath);
        
        for(int i=0; i < foundPath.Count; i++)
        {
            overedPath.Add(foundPath[i]);
        }        

        for(int i = 0;i< storedPaths.Count;i++)//ajoute les tuiles li�s au chemin des waypoints
        {
            finalPath.Add(storedPaths[i]);
        }

        for(int i = 0;i< overedPath.Count; i++)//ajoute le morceaux de chemin entre le dernier waypoint et la overed tile
        {
            finalPath.Add(overedPath[i]);
        }

        PathValidity(finalPath);
    }

    void PathValidity(List<Tile_SC> pathToValidate)
    {
        PathClear(invalidPath);
        PathClear(validPath);
        pathCost = 0;

        //calcul le cout de d�placement et la validit� du deplacement, ajoute la tuile test� dans les liste valide ou invalide en fonction
        foreach (var tile in pathToValidate)
        {
            pathCost += tile.tileInfo.terrain.terrainInfo.crossingValue;
            if (pathCost > partySpeed)
            {
                //tuile trop loin elle ajout� a la liste des invalides pour differentiation de highlight
                invalidPath.Add(tile);
            }
            else
            {
                //tuile valide elle ajout� a la liste des valides pour differentiation de highlight
                validPath.Add(tile);
            }
        }
        PathHighlight(finalPath);        
    }


    void PathClear(List<Tile_SC> pathToClear)
    {
        foreach (Tile_SC tile in pathToClear)
        {
            tile.highlightedSprite.gameObject.SetActive(false);
        }
        pathToClear.Clear();
    }

    void PathHighlight(List<Tile_SC> pathToHighlight)
    {
        //Change la couleur de la tuile de d�part
        currentTile.highlightedSprite.gameObject.SetActive(true);
        currentTile.highlightedSprite.color = colorDepart;

        //change de la bonne couleur les tuile valides
        SwitchColor(validPath, colorValid);

        //change de la bonne couleur les tuile invalides
        if(invalidPath.Count > 0)
        {
            SwitchColor(invalidPath, colorInvalid);
        }

        //colorie les waypoints
        SwitchColor(waypointsList, colorDepart);
    }

    void SwitchColor(List<Tile_SC> path, Color coulor)
    {        
        foreach (Tile_SC tile in path)
        {
            tile.highlightedSprite.gameObject.SetActive(true);
            tile.highlightedSprite.color = coulor;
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
        waypoint.highlightedSprite.gameObject.SetActive(true);
        waypoint.highlightedSprite.color = colorDepart;
        BuildStoredPath();
        PathHighlight(storedPaths);
    }

    public void RemoveWaypoint(Tile_SC waypoint)
    {
        waypointsList.Remove(waypoint);
        BuildStoredPath();
        PathHighlight(storedPaths);
    }
    #endregion

}
