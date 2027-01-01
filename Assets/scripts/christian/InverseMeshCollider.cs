using System;
using UnityEngine;

public class InvertMeshCollider : MonoBehaviour
{
    void Awake()
    {
        MeshCollider col = GetComponent<MeshCollider>();
        Mesh mesh = Instantiate(col.sharedMesh);

        for (int i = 0; i < mesh.subMeshCount; i++)
        {
            int[] tris = mesh.GetTriangles(i);
            Array.Reverse(tris);
            mesh.SetTriangles(tris, i);
        }

        col.convex = false;
        col.sharedMesh = mesh;
    }
}
