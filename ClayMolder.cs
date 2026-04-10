using UnityEngine;

public class ClayMolder : MonoBehaviour
{
    Mesh deformingMesh;
    Vector3[] originalVertices, displacedVertices;

    void Start()
    {
        // This grabs the "skin" of the sphere so we can move the points
        deformingMesh = GetComponent<MeshFilter>().mesh;
        originalVertices = deformingMesh.vertices;
        displacedVertices = new Vector3[originalVertices.Length];
        System.Array.Copy(originalVertices, displacedVertices, originalVertices.Length);
    }

    void Update()
    {
        // This part checks if you are touching the screen
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            Ray ray = Camera.main.ScreenPointToRay(touch.position);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.gameObject == gameObject)
                {
                    Deform(hit.point, 0.05f); // 0.05f is the "strength" of the dent
                }
            }
        }
    }

    void Deform(Vector3 point, float force)
    {
        for (int i = 0; i < displacedVertices.Length; i++)
        {
            Vector3 vertexWorldPos = transform.TransformPoint(displacedVertices[i]);
            float distance = Vector3.Distance(point, vertexWorldPos);

            if (distance < 0.1f) // How wide the "dent" is
            {
                Vector3 dir = (vertexWorldPos - point).normalized;
                displacedVertices[i] -= dir * (force * (0.1f - distance));
            }
        }
        deformingMesh.vertices = displacedVertices;
        deformingMesh.RecalculateNormals(); // Fixes the shadows
    }
}