using UnityEngine;
using System.Collections.Generic;

public class Tile_SC : MonoBehaviour
{
    public Tile_C tileInfo;
    [Space]
    [SerializeField] public List<Tile_SC> adjacentTiles = new List<Tile_SC>();
    public List<GameObject> detectedCubes = new List<GameObject>();

    [Header("Managers")]
    public Deplacement_SC deplacement;
    public MapGeneration_SC mapGeneration;
    FogOfWar_SC fogOfWar;

    [Header("Child objects")]
    public SpriteRenderer mainSprite;
    public SpriteRenderer highlightedSprite;
    public SpriteRenderer CloudedSprite;
    public SpriteRenderer GreyedSprite;
    public GameObject blockingModel;

    [Space]
    public bool isSliced = false;    
    public bool isClouded = false;
    bool over = false;
    

    #region Lifetime

    private void Awake()
    {
        deplacement = GetComponentInParent<Deplacement_SC>();
        mapGeneration = deplacement.GetComponentInChildren<MapGeneration_SC>();
        mapGeneration.reloadTile.AddListener(Reload);
        mapGeneration.colorTile.AddListener(ColorTerrain);
                
        deplacement.GetComponentInChildren<LandmarkGeneration_SC>().colorLandmarkTile.AddListener(ColorLandmark);
        deplacement.GetComponentInChildren<LandmarkGeneration_SC>().reloadLandmarkTile.AddListener(ReloadLandmark);

        fogOfWar = deplacement.GetComponent<FogOfWar_SC>();

        GetAdjacent();
        SetAsNonSliced();
    }

    void OnMouseOver()
    {
        if(deplacement != null && !deplacement.moving && !over)
        {
            over = true;
            deplacement.BuildFinalPath(this);
        }
        if (Input.GetMouseButtonDown(0)) { deplacement.CheckForWaypoints(this); }
    }

    private void OnMouseExit()
    {
        over = false;
    }

    #endregion

    void GetAdjacent()
    {
        //Debug.Log("get adjacent");
        //récupère les tuiles adjacentes et les ajoute dans la liste adjacentTiles
        Collider2D[] hit = Physics2D.OverlapCircleAll(transform.position, 0.8f);

        foreach (Collider2D col in hit)
        {
            if(col.gameObject != gameObject)
            {
                adjacentTiles.Add(col.GetComponent<Tile_SC>());
            }
        }
    }

    void SetAsNonSliced()
    {
        MapGeneration_SC mapGeneration = deplacement.GetComponentInChildren<MapGeneration_SC>();
        mapGeneration.nonSlicedTiles.Add(this);//penser à ajouter les conditions de placement pour éviter les bords de carte droit et les zones en longueur
    }

    public void SetClouded(bool cloudState)
    {
        //deffinit si la tuile doit être nuageuse ou non
        CloudedSprite.gameObject.SetActive(cloudState);
        isClouded = cloudState;
        if (!cloudState)
        {
            gameObject.layer = LayerMask.NameToLayer("Default");//se rend invisible pour la circle overlap
            GreyedSprite.gameObject.SetActive(false);
            fogOfWar.checkVisibility.AddListener(CheckDistanceVisibility);
        }
    }

    public void ViewCubeVerification()
    {
        if (detectedCubes.Count >= fogOfWar.minCubeToReveal || detectedCubes.Contains(blockingModel))
        {
            SetClouded(false);
        }
    }

    void CheckDistanceVisibility()
    {
        float distanceToParty = Vector3.Distance(deplacement.partyObject.transform.position , transform.position);    
        if (distanceToParty > (fogOfWar.detectionRange * 1.5f))//si la tuile est trop loin alors elle se grise 
        {
            GreyedSprite.gameObject.SetActive(true);
            gameObject.layer = LayerMask.NameToLayer("CloudedTile");//se rend visible pour le circle overlap
        }
    }

    #region Test
    void Reload()
    {
        tileInfo.parentRegion = null;
        tileInfo.parentZoneID = 0;
        tileInfo.terrain = null;
        isSliced = false;
        mapGeneration.nonSlicedTiles.Add(this);
    }

    void ReloadLandmark()
    {
        tileInfo.isLandmark = false;
        tileInfo.landmark = null;
    }

    void ColorTerrain()
    {
        GetComponentInChildren<SpriteRenderer>().color = tileInfo.isLandmark ? tileInfo.landmark.landmarkColor : tileInfo.terrain.terrainColor;
    }

    void ColorLandmark()
    {       
        if(!tileInfo.isLandmark) { return; }
        GetComponentInChildren<SpriteRenderer>().color = tileInfo.landmark.landmarkColor;
    }
    #endregion
}
