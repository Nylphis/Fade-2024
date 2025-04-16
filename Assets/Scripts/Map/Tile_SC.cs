using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;


public class Tile_SC : MonoBehaviour
{
    public Tile_C tileInfo;
    [SerializeField] public List<Tile_SC> adjacentTiles = new List<Tile_SC>();
    public Deplacement_SC moveManager;
    bool over = false;

    private void Start()
    {
        moveManager = GetComponentInParent<Deplacement_SC>();
        GetAdjacent();
    }

    #region Lifetime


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
        Debug.Log("get adjacent");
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
}
