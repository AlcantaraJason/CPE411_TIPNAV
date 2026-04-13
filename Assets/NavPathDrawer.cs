using UnityEngine;
using UnityEngine.AI; 

public class NavPathDrawer : MonoBehaviour 
{
    [Header("Navigation Objects")]
    public LineRenderer line;  
    public Transform player;    
    public Transform target;    

    [Header("Settings")]
    public float yOffset = 0.05f; 

    private NavMeshPath path;

    void Start()
    {
        path = new NavMeshPath();
        
        if (line != null)
        {
            line.alignment = LineAlignment.TransformZ; 
            line.useWorldSpace = true;
        }
    }

    void Update()
    {
        if (player == null || target == null || line == null) return;

        if (NavMesh.CalculatePath(player.position, target.position, NavMesh.AllAreas, path))
        {
            line.positionCount = path.corners.Length;

            Vector3[] pathPoints = new Vector3[path.corners.Length];
            for (int i = 0; i < path.corners.Length; i++)
            {
                pathPoints[i] = path.corners[i] + Vector3.up * yOffset;
            }

            line.SetPositions(pathPoints);
        }
    }
}
