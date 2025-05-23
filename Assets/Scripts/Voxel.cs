using UnityEngine;
using System.Collections.Generic;
using UnityEditor.AI;
using System;



/*
 * Unity Mesh Documentation:
 * https://docs.unity3d.com/6000.1/Documentation/ScriptReference/Mesh.html
 */



// MUST be Serializable so that Importing voxel assets also stores a voxel array.
[System.Serializable] 
public struct Voxel
{
    public byte x, y, z, colourIndex;
    /// ATTRIBUTES
    public float health;
    public float weight; // kg
    //public float resistance;
    //public bool explosive;
}



public class VoxelHelper
{

    /*
     TODO:
     * Use Greedy Meshing to Combine adjacent voxel faces.
     * Design it to modify an existing mesh based on a list/array of removed voxels or even added voxels (Theoretically massive performance boost).
     */
    public static Mesh CalculateMesh(Voxel[] voxels)
    {
        if (voxels == null) return null;

        //// CREATE MESH

        var mesh = new Mesh { name = "VoxelMesh" };
        List<Vector3> newVertices = new List<Vector3>();
        List<Vector2> newUV       = new List<Vector2>();
        List<int> newTriangles    = new List<int>();

        int voxelNum = 0;
        foreach (Voxel voxel in voxels)
        {
            var x = voxel.x;
            var y = voxel.y;
            var z = voxel.z;

            /// VERTICES

            newVertices.Add(new Vector3(x - 0.5f, y + 0.5f, z + 0.5f));
            newVertices.Add(new Vector3(x - 0.5f, y - 0.5f, z + 0.5f));
            newVertices.Add(new Vector3(x + 0.5f, y + 0.5f, z + 0.5f));
            newVertices.Add(new Vector3(x + 0.5f, y - 0.5f, z + 0.5f));

            newVertices.Add(new Vector3(x - 0.5f, y + 0.5f, z - 0.5f));
            newVertices.Add(new Vector3(x - 0.5f, y - 0.5f, z - 0.5f));
            newVertices.Add(new Vector3(x + 0.5f, y + 0.5f, z - 0.5f));
            newVertices.Add(new Vector3(x + 0.5f, y - 0.5f, z - 0.5f));

            /// INDICES

            int o = 6 * voxelNum; // Offset between voxels
            int[] basicCubeIndices = new int[36] {
                 0 + o, 1 + o, 2 + o, 2 + o, 3 + o, 0 + o,   // Front Face
                 4 + o, 0 + o, 3 + o, 3 + o, 7 + o, 4 + o,   // Top Face
                 4 + o, 5 + o, 1 + o, 1 + o, 0 + o, 4 + o,   // Left Face
                 3 + o, 2 + o, 6 + o, 6 + o, 7 + o, 3 + o,   // Right Face
                 1 + o, 5 + o, 6 + o, 6 + o, 2 + o, 1 + o,   // Bottom Face
                 7 + o, 6 + o, 5 + o, 5 + o, 4 + o, 7 + o    // Back Face
            };
            newTriangles.AddRange(basicCubeIndices);

            voxelNum++;
        }

        mesh.vertices  = newVertices.ToArray();
        mesh.uv        = newUV.ToArray();   
        mesh.triangles = newTriangles.ToArray();

        return mesh;
    }
}
