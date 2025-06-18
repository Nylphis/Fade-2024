using UnityEngine;

public class Region_SC : MonoBehaviour
{
    public Region_C regionInfo;

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        // Calcul des coins
        Vector3 corner1 = new Vector3(regionInfo.XmaxYmaxCorner.x, regionInfo.XmaxYmaxCorner.y, -0.2f);
        Vector3 corner2 = new Vector3(regionInfo.XminYminCorner.x, regionInfo.XmaxYmaxCorner.y, -0.2f);
        Vector3 corner3 = new Vector3(regionInfo.XminYminCorner.x, regionInfo.XminYminCorner.y, -0.2f);
        Vector3 corner4 = new Vector3(regionInfo.XmaxYmaxCorner.x, regionInfo.XminYminCorner.y, -0.2f);
        // Tracer les côtés
        Gizmos.DrawLine(corner1, corner2);
        Gizmos.DrawLine(corner2, corner3);
        Gizmos.DrawLine(corner3, corner4);
        Gizmos.DrawLine(corner4, corner1);
    }
}
