using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using static UnityEngine.UI.Image;

public class FogOfWar_SC : MonoBehaviour
{
    Deplacement_SC deplacementScript;

    public List<Tile_SC> tilesInRange = new List<Tile_SC>();

    [HideInInspector] public UnityEvent checkVisibility = new UnityEvent();

    [Header("Raycats values")]
    [SerializeField] LayerMask cloudedMask;
    [SerializeField] LayerMask cubeMask;
    public float detectionRange;
    public int rayCount = 1;
    public int minCubeToReveal = 3;


    private void Start()
    {
        deplacementScript = GetComponent<Deplacement_SC>();
        deplacementScript.onNewTile.AddListener(GetInRangeTile);
        //GetInRangeTile();
    }

    void GetInRangeTile()
    {
        //vide la liste avant de la remplir avec les nouvelles tiles
        tilesInRange.Clear();

        Vector3 castStart = (deplacementScript.partyObject.transform.position + Vector3.forward);
        
        //récupère les tiles à portée detectionRange de l'equipe
        Collider2D[] colliders2D = Physics2D.OverlapCircleAll(castStart, detectionRange, cloudedMask);
        
        Debug.Log("Colliders detected = " + colliders2D.Length);
        

        //recupère les scripts liés au colliders des tuiles
        foreach (Collider2D collider in colliders2D)
        {            
            Tile_SC tile = collider.GetComponent<Tile_SC>();
            tilesInRange.Add(tile);
            tile.detectedCubes.Clear();
        }

        //trigger l'event check visibility pour la vérif de distance des tuiles déjà découverte
        checkVisibility.Invoke();

        //POUR LE MOMENT\\
        //lances les rays pour comptabiliser les viewCube vue pour chaque tuiles
        CastRays();
        //les tuiles vérifie si suffisament de leur surface est visible et se revèle en fonction
        ClearSkyTiles();
    }

    void ClearSkyTiles()
    {
        foreach(Tile_SC tile in tilesInRange)
        {
            tile.ViewCubeVerification();
        }
    }

    void CastRays()
    {
        Vector3 origin = deplacementScript.partyObject.transform.position;
        float angle = 0;

        //casts les multiples ray qui font le tour du perso, la boulce ajoute au sein des tuiles les viewCube associés
        for (int i = 0; i <= rayCount; i++)
        {
            //calcul la direction dans laquelle le ray doit être envoyé
            float angleRad = angle * (Mathf.PI / 180f);
            Vector3 vectorFromAngle = new Vector3(Mathf.Cos(angleRad), Mathf.Sin(angleRad));
            Vector3 direction = origin + vectorFromAngle * detectionRange;

            RaycastHit[] raycastHit = Physics.RaycastAll(origin + vectorFromAngle * mult, vectorFromAngle, detectionRange, cubeMask);//cast du ray depuis l'equipe

            //trie les hits par distance à l'équipe
            raycastHit.Sort((a, b) => Vector3.Distance(b.transform.position, origin).CompareTo(Vector3.Distance(a.transform.position, origin)));
            
            //vérifie la présence d'une tuile bloquante et ressort l'index de la tuile bloquante
            int blockingIndex = 0;
            for(int j = 0; j < raycastHit.Length; j++)
            {
                Collider collider = raycastHit[j].collider;
                Tile_SC tile = collider.GetComponentInParent<Tile_SC>();
                Tile_C tileInfo = tile.tileInfo;
                if (tile.tileInfo.terrain.isBlocking)
                {
                    blockingIndex= j;                    
                }
            }

            //reconstruit les hits en excluants les tuile après le bloquant
            List<RaycastHit> hits = raycastHit.Skip(blockingIndex).ToList();

            angle -= 360 / rayCount;

            //parcours les hits pour les comptabiliser au sein de la tuile
            foreach (RaycastHit hit in hits) 
            {
                GameObject detectedCube = hit.collider.gameObject;
                Tile_SC linkedTile = detectedCube.GetComponentInParent<Tile_SC>();
                if (!linkedTile.detectedCubes.Contains(detectedCube))
                {
                    linkedTile.detectedCubes.Add(detectedCube);
                }
            }           
        }

           
    }




    #region Test
    
    [Button(ButtonSizes.Large)]
    void ClearFog()
    {
        GetInRangeTile();
    }

    /*
    private void OnDrawGizmosSelected()
    {
        Vector3 origin = GetComponent<Deplacement_SC>().partyObject.transform.position;
        
        Gizmos.color = Color.green;
        //Gizmos.DrawWireSphere(origin, detectionRange);

        float angle = 0;
        for (int i = 0; i < rayCount; i++) 
        {
            //calcul la direction dans laquelle le ray doit être envoyé
            float angleRad = angle * (Mathf.PI / 180f);
            Vector3 vectorFromAngle = new Vector3(Mathf.Cos(angleRad), Mathf.Sin(angleRad));
            Vector3 direction = origin + vectorFromAngle * detectionRange;

            Gizmos.DrawLine(origin, direction);
            angle -= 360 / rayCount;
        }

    }
    */

    public float mult = 0.5f;
    private void OnDrawGizmos()
    {
        Vector3 origin = GetComponent<Deplacement_SC>().partyObject.transform.position;

        Gizmos.color = Color.green;        

        float angle = 0;
        for (int i = 0; i < rayCount; i++)
        {
            //calcul la direction dans laquelle le ray doit être envoyé
            float angleRad = angle * (Mathf.PI / 180f);
            Vector3 vectorFromAngle = new Vector3(Mathf.Cos(angleRad), Mathf.Sin(angleRad));
            Vector3 direction = origin + vectorFromAngle * detectionRange;

            Gizmos.DrawLine(origin + vectorFromAngle*mult, direction);
            angle -= 360 / rayCount;
        }
    }
    #endregion
}
