using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class FogOfWar_SC : MonoBehaviour
{
    Deplacement_SC deplacementScript;

    public float detectionRange;
    public List<Tile_SC> tilesInRange = new List<Tile_SC>();

    [HideInInspector] public UnityEvent checkVisibility = new UnityEvent();


    private void Start()
    {
        deplacementScript = GetComponent<Deplacement_SC>();
        deplacementScript.onNewTile.AddListener(GetInRangeTile);
        GetInRangeTile();
    }

    void GetInRangeTile()
    {
        //vide la liste avant de la remplir avec les nouvelles tiles
        tilesInRange.Clear();

        Vector3 castStart = (deplacementScript.partyObject.transform.position + Vector3.forward);
        
        //récupère les tiles à portée detectionRange de l'equipe
        Collider2D[] colliders2D = Physics2D.OverlapCircleAll(castStart, detectionRange, LayerMask.GetMask("CloudedTile"));
        
        Debug.Log("Colliders detected = " + colliders2D.Length);
        

        //recupère les scripts liés au colliders des tuiles
        foreach (Collider2D collider in colliders2D)
        {            
            tilesInRange.Add(collider.GetComponent<Tile_SC>());
        }

        //trigger l'event check visibility pour la vérif de distance des tuiles déjà découverte
        checkVisibility.Invoke();

        //POUR LE MOMENT\\
        ClearSkyTiles();
    }

    void ClearSkyTiles()
    {
        foreach(Tile_SC tile in tilesInRange)
        {
            tile.SetClouded(false);
        }
    }


    #region Test
    
    [Button(ButtonSizes.Large)]
    void ClearFog()
    {
        GetInRangeTile();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(GetComponent<Deplacement_SC>().partyObject.transform.position, detectionRange);
    }
    #endregion
}
