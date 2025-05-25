using UnityEngine;
using System.Collections.Generic;
using UnityEditor.AI;
using System;



/*
 * Unity Mesh Documentation:
 * https://docs.unity3d.com/6000.1/Documentation/ScriptReference/Mesh.html
 * 
 * Unity uses CLOCKWISE winding order for Faces
 * 
 * Index Buffer Limit:
 * https://docs.unity3d.com/6000.1/Documentation/ScriptReference/Mesh-indexFormat.html
 */



// MUST be Serializable so that Importing voxel assets also stores a voxel array.
[System.Serializable] 
public struct Voxel
{
    /// CORE
    //public int x, y, z;
    public byte colourIndex;
    /// ATTRIBUTES
    public float health;
    public float weight; // kg
    //public float resistance;
    //public bool explosive;
}



public class VoxelHelper
{
    const int COLOUR_PALLETE_SIZE = 256; // This is the total size of Magicavoxel Colour Palletes.

    // Super simple mesh calculation method, just simply create a cube for each voxel.
    // The Voxel struct itself stores its position. (At least it did originally).
    //public static Mesh CalculateMesh(Voxel[] voxels)
    //{
    //    if (voxels == null) return null;

    //    //// CREATE MESH

    //    var mesh = new Mesh { name = "VoxelMesh" };
    //    List<Vector3> newVertices = new List<Vector3>();
    //    List<Vector2> newUV = new List<Vector2>();
    //    List<int> newTriangles = new List<int>();

    //    //// TEMP // Just to render the horribly optimised models for now
    //    mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
    //    //// TEMP

    //    int voxelNum = 0;
    //    foreach (Voxel voxel in voxels)
    //    {
    //        var x = voxel.x;
    //        var y = voxel.y;
    //        var z = voxel.z;

    //        /// VERTICES

    //        // Front
    //        newVertices.Add(new Vector3(x + 0.5f, y - 0.5f, z - 0.5f));
    //        newVertices.Add(new Vector3(x - 0.5f, y - 0.5f, z - 0.5f));
    //        newVertices.Add(new Vector3(x - 0.5f, y + 0.5f, z - 0.5f));
    //        newVertices.Add(new Vector3(x + 0.5f, y + 0.5f, z - 0.5f));
    //        // Back
    //        newVertices.Add(new Vector3(x - 0.5f, y - 0.5f, z + 0.5f));
    //        newVertices.Add(new Vector3(x + 0.5f, y - 0.5f, z + 0.5f));
    //        newVertices.Add(new Vector3(x + 0.5f, y + 0.5f, z + 0.5f));
    //        newVertices.Add(new Vector3(x - 0.5f, y + 0.5f, z + 0.5f));
    //        // Left
    //        newVertices.Add(new Vector3(x + 0.5f, y - 0.5f, z - 0.5f));
    //        newVertices.Add(new Vector3(x + 0.5f, y + 0.5f, z - 0.5f));
    //        newVertices.Add(new Vector3(x + 0.5f, y + 0.5f, z + 0.5f));
    //        newVertices.Add(new Vector3(x + 0.5f, y - 0.5f, z + 0.5f));
    //        // Right
    //        newVertices.Add(new Vector3(x - 0.5f, y + 0.5f, z - 0.5f));
    //        newVertices.Add(new Vector3(x - 0.5f, y - 0.5f, z - 0.5f));
    //        newVertices.Add(new Vector3(x - 0.5f, y - 0.5f, z + 0.5f));
    //        newVertices.Add(new Vector3(x - 0.5f, y + 0.5f, z + 0.5f));
    //        // Top
    //        newVertices.Add(new Vector3(x - 0.5f, y - 0.5f, z - 0.5f));
    //        newVertices.Add(new Vector3(x + 0.5f, y - 0.5f, z - 0.5f));
    //        newVertices.Add(new Vector3(x + 0.5f, y - 0.5f, z + 0.5f));
    //        newVertices.Add(new Vector3(x - 0.5f, y - 0.5f, z + 0.5f));
    //        // Bottom
    //        newVertices.Add(new Vector3(x + 0.5f, y + 0.5f, z - 0.5f));
    //        newVertices.Add(new Vector3(x - 0.5f, y + 0.5f, z - 0.5f));
    //        newVertices.Add(new Vector3(x - 0.5f, y + 0.5f, z + 0.5f));
    //        newVertices.Add(new Vector3(x + 0.5f, y + 0.5f, z + 0.5f));

    //        /// UVs

    //        var colourOffset = 1.0f / COLOUR_PALLETE_SIZE;
    //        var colourPosition = colourOffset * voxel.colourIndex;
    //        for (int i = 0; i < 6; i++)
    //        {
    //            //newUV.Add(new Vector2(0, 1));
    //            //newUV.Add(new Vector2(1, 1));
    //            //newUV.Add(new Vector2(1, 0));
    //            //newUV.Add(new Vector2(0, 0));

    //            newUV.Add(new Vector2(colourPosition - colourOffset, colourPosition));
    //            newUV.Add(new Vector2(colourPosition, colourPosition));
    //            newUV.Add(new Vector2(colourPosition, colourPosition - colourOffset));
    //            newUV.Add(new Vector2(colourPosition - colourOffset, colourPosition - colourOffset));
    //        }

    //        /// INDICES

    //        int o = 24 * voxelNum; // Offset between voxels
    //        int[] cubeIndices = new int[36] {
    //            0 + o, 1 + o, 2 + o, 2 + o, 3 + o, 0 + o,		// Front Face
			 //   4 + o, 5 + o, 6 + o, 6 + o, 7 + o, 4 + o,		// Back Face
			 //   8 + o, 9 + o, 10 + o, 10 + o, 11 + o, 8 + o,	// Left Face
			 //   12 + o, 13 + o, 14 + o, 14 + o, 15 + o, 12 + o, // Right Face
			 //   16 + o, 17 + o, 18 + o, 18 + o, 19 + o, 16 + o, // Top Face
			 //   20 + o, 21 + o, 22 + o, 22 + o, 23 + o, 20 + o  // Bottom Face
    //        };
    //        newTriangles.AddRange(cubeIndices);

    //        voxelNum++;

    //        //// DEBUG
    //        //if (voxelNum >= 2500)
    //        //{
    //        //    break;
    //        //}
    //        // Max Limit if using the standard 16 bit index buffers, 32 bit ideally should NOT be used!
    //        //if(newVertices.Count >= 65000)
    //        //{
    //        //    break;
    //        //}
    //        //// DEBUG
    //    }

    //    mesh.vertices = newVertices.ToArray();
    //    mesh.uv = newUV.ToArray();
    //    mesh.triangles = newTriangles.ToArray();

    //    return mesh;
    //}

    // More complicated method, use Greedy Meshing to merge adjacent faces. Additionally doesn't create vertices for internal/hidden voxels.
    // By storing position via the dictionary, I can now quickly access / check for adjacent voxels.

    /*
     OPTIMIZATION OPPORTUNITIES:
     * Can combine checks for adjacent voxels with the vertex creation, when I check for an adjacent voxel and it exists, it will recursivelly handle face creation.
     */
    public static Mesh CalculateMesh(Dictionary<Vector3Int, Voxel> voxels)
    {
        if (voxels == null) return null;

        //// PREP VARIABLES

        //HashSet<Vector3Int> processedVoxels; // To prevent reprocessing of a voxel, add them to this list as they are calculated

        //// CREATE MESH

        var mesh                  = new Mesh { name = "VoxelMesh" };
        List<Vector3> newVertices = new List<Vector3>();
        List<Vector2> newUV       = new List<Vector2>();
        List<int> newTriangles    = new List<int>();

        //// TEMP // Just to render the horribly optimised models for now
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        //// TEMP

        int voxelNum = 0;
        foreach ( var (position,voxel) in voxels)
        {
            var x = position.x;
            var y = position.y;
            var z = position.z;

            /// VERTICES, UVs & INDICES
            // Only draw a face if there isn't a voxel on that side.

            int o = newVertices.Count; // Offset between voxels

            // Front
            if (!voxels.ContainsKey(new Vector3Int(position.x, position.y, position.z - 1)))
            {
                newVertices.Add(new Vector3(x + 0.5f, y - 0.5f, z - 0.5f));
                newVertices.Add(new Vector3(x - 0.5f, y - 0.5f, z - 0.5f));
                newVertices.Add(new Vector3(x - 0.5f, y + 0.5f, z - 0.5f));
                newVertices.Add(new Vector3(x + 0.5f, y + 0.5f, z - 0.5f));

                generateVoxelFaceUVs(newUV, voxel.colourIndex);

                int[] faceIndices = new int[6] { 0 + o, 1 + o, 2 + o, 2 + o, 3 + o, 0 + o };
                newTriangles.AddRange(faceIndices);
                o += 4;
            }
            // Back
            if (!voxels.ContainsKey(new Vector3Int(position.x, position.y, position.z + 1)))
            {
                newVertices.Add(new Vector3(x - 0.5f, y - 0.5f, z + 0.5f));
                newVertices.Add(new Vector3(x + 0.5f, y - 0.5f, z + 0.5f));
                newVertices.Add(new Vector3(x + 0.5f, y + 0.5f, z + 0.5f));
                newVertices.Add(new Vector3(x - 0.5f, y + 0.5f, z + 0.5f));

                generateVoxelFaceUVs(newUV, voxel.colourIndex);

                int[] faceIndices = new int[6] { 0 + o, 1 + o, 2 + o, 2 + o, 3 + o, 0 + o };
                newTriangles.AddRange(faceIndices);
                o += 4;
            }
            // Left
            if (!voxels.ContainsKey(new Vector3Int(position.x + 1, position.y, position.z)))
            {
                newVertices.Add(new Vector3(x + 0.5f, y - 0.5f, z - 0.5f));
                newVertices.Add(new Vector3(x + 0.5f, y + 0.5f, z - 0.5f));
                newVertices.Add(new Vector3(x + 0.5f, y + 0.5f, z + 0.5f));
                newVertices.Add(new Vector3(x + 0.5f, y - 0.5f, z + 0.5f));

                generateVoxelFaceUVs(newUV, voxel.colourIndex);

                int[] faceIndices = new int[6] { 0 + o, 1 + o, 2 + o, 2 + o, 3 + o, 0 + o };
                newTriangles.AddRange(faceIndices);
                o += 4;
            }
            // Right
            if (!voxels.ContainsKey(new Vector3Int(position.x - 1, position.y, position.z)))
            {
                newVertices.Add(new Vector3(x - 0.5f, y + 0.5f, z - 0.5f));
                newVertices.Add(new Vector3(x - 0.5f, y - 0.5f, z - 0.5f));
                newVertices.Add(new Vector3(x - 0.5f, y - 0.5f, z + 0.5f));
                newVertices.Add(new Vector3(x - 0.5f, y + 0.5f, z + 0.5f));

                generateVoxelFaceUVs(newUV, voxel.colourIndex);

                int[] faceIndices = new int[6] { 0 + o, 1 + o, 2 + o, 2 + o, 3 + o, 0 + o };
                newTriangles.AddRange(faceIndices);
                o += 4;
            }
            // Top
            if (!voxels.ContainsKey(new Vector3Int(position.x, position.y - 1, position.z)))
            {
                newVertices.Add(new Vector3(x - 0.5f, y - 0.5f, z - 0.5f));
                newVertices.Add(new Vector3(x + 0.5f, y - 0.5f, z - 0.5f));
                newVertices.Add(new Vector3(x + 0.5f, y - 0.5f, z + 0.5f));
                newVertices.Add(new Vector3(x - 0.5f, y - 0.5f, z + 0.5f));

                generateVoxelFaceUVs(newUV, voxel.colourIndex);

                int[] faceIndices = new int[6] { 0 + o, 1 + o, 2 + o, 2 + o, 3 + o, 0 + o };
                newTriangles.AddRange(faceIndices);
                o += 4;
            }
            // Bottom
            if (!voxels.ContainsKey(new Vector3Int(position.x, position.y + 1, position.z)))
            {
                newVertices.Add(new Vector3(x + 0.5f, y + 0.5f, z - 0.5f));
                newVertices.Add(new Vector3(x - 0.5f, y + 0.5f, z - 0.5f));
                newVertices.Add(new Vector3(x - 0.5f, y + 0.5f, z + 0.5f));
                newVertices.Add(new Vector3(x + 0.5f, y + 0.5f, z + 0.5f));

                generateVoxelFaceUVs(newUV, voxel.colourIndex);

                int[] faceIndices = new int[6] { 0 + o, 1 + o, 2 + o, 2 + o, 3 + o, 0 + o };
                newTriangles.AddRange(faceIndices);
                o += 4;
            }

            voxelNum++;
        }

        mesh.vertices = newVertices.ToArray();
        mesh.uv = newUV.ToArray();
        mesh.triangles = newTriangles.ToArray();

        return mesh;
    }

    private static void generateVoxelFaceUVs(List<Vector2> newUV, byte colourIndex)
    {
        var colourOffset = 1.0f / COLOUR_PALLETE_SIZE;
        var colourPosition = colourOffset * colourIndex;

        newUV.Add(new Vector2(colourPosition - colourOffset, colourPosition));
        newUV.Add(new Vector2(colourPosition, colourPosition));
        newUV.Add(new Vector2(colourPosition, colourPosition - colourOffset));
        newUV.Add(new Vector2(colourPosition - colourOffset, colourPosition - colourOffset));
    }
}


/* 8 Vertex Cube
    // Front
    newVertices.Add(new Vector3(x - 0.5f, y + 0.5f, z + 0.5f));
    newVertices.Add(new Vector3(x - 0.5f, y - 0.5f, z + 0.5f));
    newVertices.Add(new Vector3(x + 0.5f, y + 0.5f, z + 0.5f));
    newVertices.Add(new Vector3(x + 0.5f, y - 0.5f, z + 0.5f));
    // Back
    newVertices.Add(new Vector3(x - 0.5f, y + 0.5f, z - 0.5f));
    newVertices.Add(new Vector3(x - 0.5f, y - 0.5f, z - 0.5f));
    newVertices.Add(new Vector3(x + 0.5f, y + 0.5f, z - 0.5f));
    newVertices.Add(new Vector3(x + 0.5f, y - 0.5f, z - 0.5f));
    
    /// INDICES
    
    int o = 6 * voxelNum; // Offset between voxels
    int[] cubeIndices = new int[36] {
         0 + o, 1 + o, 2 + o, 2 + o, 3 + o, 0 + o,   // Front Face
         4 + o, 0 + o, 3 + o, 3 + o, 7 + o, 4 + o,   // Top Face
         4 + o, 5 + o, 1 + o, 1 + o, 0 + o, 4 + o,   // Left Face
         3 + o, 2 + o, 6 + o, 6 + o, 7 + o, 3 + o,   // Right Face
         1 + o, 5 + o, 6 + o, 6 + o, 2 + o, 1 + o,   // Bottom Face
         7 + o, 6 + o, 5 + o, 5 + o, 4 + o, 7 + o    // Back Face
    };
*/