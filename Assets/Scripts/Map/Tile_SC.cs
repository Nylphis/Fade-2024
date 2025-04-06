using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;


public class Tile_SC : MonoBehaviour
{
    public Tile_C tileInfo;
    [SerializeField] public List<Tile_SC> adjacentTiles = new List<Tile_SC>();

    private void Start()
    {
        GetAdjacent();
    }


    void GetAdjacent()
    {
        //récupère les tuiles adjacentes et les ajoute dans la liste adjacentTiles
        Collider[] hit = Physics.OverlapSphere(transform.position, 1.1f);

        foreach (Collider col in hit)
        {
            if(col.gameObject != gameObject)
            {
                adjacentTiles.Add(col.GetComponent<Tile_SC>());
            }
        }
    }
}
