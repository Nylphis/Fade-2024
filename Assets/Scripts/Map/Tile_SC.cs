using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;


public class Tile_SC : MonoBehaviour
{
    public Tile_C tileInfo;
    [Space]
    [SerializeField] public List<Tile_SC> adjacentTiles = new List<Tile_SC>();
    [Header("Managers")]
    public Deplacement_SC moveManager;
    public MapGeneration_SC mapGeneration;
    public SpriteRenderer mainSprite;
    public SpriteRenderer highlightedSprite;
    public bool isSliced = false;    
    bool over = false;


    

    #region Lifetime

    private void Awake()
    {
        moveManager = GetComponentInParent<Deplacement_SC>();
        mapGeneration = moveManager.GetComponentInChildren<MapGeneration_SC>();
        mapGeneration.reloadTile.AddListener(Reload);
        mapGeneration.colorTile.AddListener(ColorTerrain);
                
        moveManager.GetComponentInChildren<LandmarkGeneration_SC>().colorLandmarkTile.AddListener(ColorLandmark);
        moveManager.GetComponentInChildren<LandmarkGeneration_SC>().reloadLandmarkTile.AddListener(ReloadLandmark);

        GetAdjacent();
        SetAsNonSliced();
    }

    void OnMouseOver()
    {
        if(moveManager != null && !moveManager.moving && !over)
        {
            over = true;
            moveManager.BuildFinalPath(this);
        }
        if (Input.GetMouseButtonDown(0)) { moveManager.CheckForWaypoints(this); }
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
        MapGeneration_SC mapGeneration = moveManager.GetComponentInChildren<MapGeneration_SC>();
        mapGeneration.nonSlicedTiles.Add(this);//penser à ajouter les conditions de placement pour éviter les bords de carte droit et les zones en longueur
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
