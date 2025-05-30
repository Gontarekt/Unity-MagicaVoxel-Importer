using UnityEngine;
using System.Collections.Generic;
using UnityEditor.AI;
using System;
using UnityEngine.UIElements;
using System.Diagnostics;



/*
 * Unity Mesh Documentation:
 * https://docs.unity3d.com/6000.1/Documentation/ScriptReference/Mesh.html
 * 
 * Unity uses CLOCKWISE winding order for Faces
 * 
 * Index Buffer Limit:
 * https://docs.unity3d.com/6000.1/Documentation/ScriptReference/Mesh-indexFormat.html
 */

/* TIMING
 Dictionary & No Chunks
 * 34724 Mesh | 45 ms | Culling-Meshing | Note: o(n) time complexity, removing half the voxels lowered the average time to 20ms.
 * 34724 Mesh | 130 ms | Greedy-Meshing |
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
    static readonly int COLOUR_PALLETE_SIZE = 256; // This is the total size of Magicavoxel Colour Palletes.

    public enum VoxelFaces
    {
        Back   = 0,
        Front  = 1,
        Right  = 2,
        Left   = 3,
        Bottom = 4,
        Top    = 5
    }
    static readonly Vector3Int[] FaceDirections = new Vector3Int[]
    {
        new Vector3Int( 0,  0, -1), // Back
        new Vector3Int( 0,  0,  1), // Front
        new Vector3Int( 1,  0,  0), // Right
        new Vector3Int(-1,  0,  0), // Left
        new Vector3Int( 0, -1,  0), // Bottom
        new Vector3Int( 0,  1,  0)  // Top
    };
    static readonly Vector3[][] FaceVertexOffsets = new Vector3[][]
    {
        // Back // -Z
        new Vector3[]
        {
            new Vector3( 0.5f, -0.5f, -0.5f),
            new Vector3(-0.5f, -0.5f, -0.5f),
            new Vector3(-0.5f,  0.5f, -0.5f),
            new Vector3( 0.5f,  0.5f, -0.5f),
        },
        // Front // +Z
        new Vector3[]
        {
            new Vector3(-0.5f, -0.5f,  0.5f),
            new Vector3( 0.5f, -0.5f,  0.5f),
            new Vector3( 0.5f,  0.5f,  0.5f),
            new Vector3(-0.5f,  0.5f,  0.5f),
        },
        // Right // +X
        new Vector3[]
        {
            new Vector3( 0.5f, -0.5f, -0.5f),
            new Vector3( 0.5f,  0.5f, -0.5f),
            new Vector3( 0.5f,  0.5f,  0.5f),
            new Vector3( 0.5f, -0.5f,  0.5f),
        },
        // Left // -X
        new Vector3[]
        {
            new Vector3(-0.5f,  0.5f, -0.5f),
            new Vector3(-0.5f, -0.5f, -0.5f),
            new Vector3(-0.5f, -0.5f,  0.5f),
            new Vector3(-0.5f,  0.5f,  0.5f),
        },
        // Bottom // -Y
        new Vector3[]
        {
            new Vector3(-0.5f, -0.5f, -0.5f),
            new Vector3( 0.5f, -0.5f, -0.5f),
            new Vector3( 0.5f, -0.5f,  0.5f),
            new Vector3(-0.5f, -0.5f,  0.5f),
        },
        // Top // +Y
        new Vector3[]
        {
            new Vector3( 0.5f,  0.5f, -0.5f),
            new Vector3(-0.5f,  0.5f, -0.5f),
            new Vector3(-0.5f,  0.5f,  0.5f),
            new Vector3( 0.5f,  0.5f,  0.5f),
        }
     };

    // Uses Greedy Meshing to merge adjacent faces. Additionally doesn't create vertices for internal/hidden voxels.
    // By storing position via the dictionary, I can now quickly access / check for adjacent voxels.
    public static Mesh CalculateMesh(Dictionary<Vector3Int, Voxel> voxels)
    {
        if (voxels == null) return null;

        Stopwatch stopwatch = new Stopwatch();
        stopwatch.Start();

        //// CREATE MESH

        var mesh                  = new Mesh { name = "VoxelMesh" };
        List<Vector3> newVertices = new List<Vector3>();
        List<Vector2> newUV       = new List<Vector2>();
        List<int> newTriangles    = new List<int>();
       
        int voxelNum = 0;
        foreach ( var (position,voxel) in voxels)
        {
            var x = position.x;
            var y = position.y;
            var z = position.z;

            /// VERTICES, UVs & INDICES
            // Only draw a face if there isn't a voxel on that side.

            int o = newVertices.Count; // Offset between voxels

            // Back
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
            // Front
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
            // Right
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
            // Left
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
            // Bottom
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
            // Top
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
        
        if(newVertices.Count >= 65535)
        {
            // Allows up to 4 billion vertices, but may cause issues.
            // May be better to split up the mesh instead
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        }

        mesh.vertices = newVertices.ToArray();
        mesh.uv = newUV.ToArray();
        mesh.triangles = newTriangles.ToArray();

        mesh.RecalculateBounds();
        mesh.RecalculateNormals();

        stopwatch.Stop();
        UnityEngine.Debug.Log("Time to generate mesh: " + stopwatch.ElapsedMilliseconds + " ms");

        return mesh;
    }

    private static void generateVoxelFaceUVs(List<Vector2> newUV, byte colourIndex)
    {
        var colourOffset   = 1.0f / COLOUR_PALLETE_SIZE;
        var colourPosition = colourOffset * colourIndex;

        newUV.Add(new Vector2(colourPosition - colourOffset, colourPosition));
        newUV.Add(new Vector2(colourPosition, colourPosition));
        newUV.Add(new Vector2(colourPosition, colourPosition - colourOffset));
        newUV.Add(new Vector2(colourPosition - colourOffset, colourPosition - colourOffset));
    }

    public static Mesh CalculateGreedyMesh(Dictionary<Vector3Int, Voxel> voxels)
    {
        if (voxels == null) return null;

        Stopwatch stopwatch = new Stopwatch();
        stopwatch.Start();

        //// CREATE MESH

        var mesh                  = new Mesh { name = "VoxelMesh" };
        List<Vector3> newVertices = new List<Vector3>();
        List<Vector2> newUV       = new List<Vector2>();
        List<int> newTriangles    = new List<int>();

        HashSet<(Vector3Int position, Vector3Int direction)> processedVoxels = new HashSet<(Vector3Int position, Vector3Int direction)>();

        foreach (var (position, voxel) in voxels)
        {
            greedyMeshDirection(newVertices, newUV, newTriangles, voxels, processedVoxels, position, voxel, VoxelFaces.Back);
            greedyMeshDirection(newVertices, newUV, newTriangles, voxels, processedVoxels, position, voxel, VoxelFaces.Front);
            greedyMeshDirection(newVertices, newUV, newTriangles, voxels, processedVoxels, position, voxel, VoxelFaces.Right);
            greedyMeshDirection(newVertices, newUV, newTriangles, voxels, processedVoxels, position, voxel, VoxelFaces.Left);
            greedyMeshDirection(newVertices, newUV, newTriangles, voxels, processedVoxels, position, voxel, VoxelFaces.Bottom);
            greedyMeshDirection(newVertices, newUV, newTriangles, voxels, processedVoxels, position, voxel, VoxelFaces.Top);
        }

        if (newVertices.Count >= 65535)
        {
            // Allows up to 4 billion vertices, but may cause issues.
            // May be better to split up the mesh instead
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        }

        mesh.vertices = newVertices.ToArray();
        mesh.uv = newUV.ToArray();
        mesh.triangles = newTriangles.ToArray();

        mesh.RecalculateBounds();
        mesh.RecalculateNormals();

        stopwatch.Stop();
        UnityEngine.Debug.Log("Time to generate mesh: " + stopwatch.ElapsedMilliseconds + " ms");

        return mesh;
    }

    static private void greedyMeshDirection(List<Vector3> newVertices, List<Vector2> newUV, List<int> newTriangles, Dictionary<Vector3Int, Voxel> voxels, HashSet<(Vector3Int position, Vector3Int direction)> processedVoxels, Vector3Int position, Voxel voxel, VoxelFaces voxelFace)
    {
        Vector3Int faceDirection = FaceDirections[((int)voxelFace)];
        // Check if Voxel is already part of a calculated face & if voxel face is concealed
        if (!processedVoxels.Contains((position, faceDirection)) && !voxels.ContainsKey(position + faceDirection))
        {
            // Get the perpendicular directions
            Vector3Int direction1 = new Vector3Int(0,0,0);
            Vector3Int direction2 = new Vector3Int(0,0,0);
            if (faceDirection.x < 0) { direction1.y = 1; direction2.z = 1; }
            else if (faceDirection.x > 0) { direction1.y = -1; direction2.z = 1; }
            else if (faceDirection.y < 0) { direction1.x = -1; direction2.z = 1; }
            else if (faceDirection.y > 0) { direction1.x = 1; direction2.z = 1; }
            else if (faceDirection.z < 0) { direction1.x = 1; ; direction2.y = 1; }
            else { direction1.x = -1; direction2.y = 1; }

            processedVoxels.Add((position, faceDirection));
            Vector3Int corner1 = position; // +U, -V
            Vector3Int corner2 = position; // +U, +V
            Vector3Int corner3 = position; // -U, -V
            Vector3Int corner4 = position; // -U, +V

            ///// Check Adjacent Voxels              
            //// X                   
            /// Corner 1 & 2 // +U
            Vector3Int scanDirection = direction1;
            corner1 += scanDirection;
            // Check scannedVoxel exists // Check voxel is of same texture // Check voxel isn't concealed
            while (voxels.ContainsKey(corner1) && (voxels[corner1].colourIndex == voxel.colourIndex) && !voxels.ContainsKey(corner1 + faceDirection) && !processedVoxels.Contains((corner1, faceDirection)))
            {
                processedVoxels.Add((corner1, faceDirection));
                corner1 += scanDirection;
            }
            corner1 -= scanDirection;
            corner2 = corner1;

            /// Corner 3 & 4 // -U
            scanDirection = direction1 * (-1);
            corner3 += scanDirection;
            while (voxels.ContainsKey(corner3) && (voxels[corner3].colourIndex == voxel.colourIndex) && !voxels.ContainsKey(corner3 + faceDirection) && !processedVoxels.Contains((corner3, faceDirection)))
            {
                processedVoxels.Add((corner3, faceDirection));
                corner3 += scanDirection;
            }
            corner3 -= scanDirection;
            corner4 = corner3;

            //// Y                    
            /// Corner 2 & 4 // +V
            scanDirection           = direction2;
            Vector3Int scannedVoxel = new Vector3Int();
            bool canExpand          = true;
            while (canExpand)
            {
                scannedVoxel = corner2 + scanDirection;
                while (true)
                {
                    if (voxels.ContainsKey(scannedVoxel) && 
                        (voxels[scannedVoxel].colourIndex == voxel.colourIndex) && 
                        !voxels.ContainsKey(scannedVoxel + faceDirection) && 
                        !processedVoxels.Contains((scannedVoxel, faceDirection)))
                    {
                        if (scannedVoxel == corner4 + scanDirection)
                        {
                            break;
                        }
                        scannedVoxel += direction1 * (-1);
                    }
                    else
                    {
                        canExpand = false;
                        break;
                    }
                }

                if (canExpand)
                {
                    scannedVoxel = corner2 + scanDirection;
                    while (true)
                    {
                        processedVoxels.Add((scannedVoxel, faceDirection));

                        if(scannedVoxel == corner4 + scanDirection)
                        {
                            break;
                        }
                        scannedVoxel += direction1 * (-1);
                    }
                    corner2 += scanDirection;
                    corner4 += scanDirection;
                }
            }

            /// Corner 1 & 3 // -V
            scanDirection = direction2 * (-1);
            canExpand     = true;
            while (canExpand)
            {                  
                scannedVoxel = corner1 + scanDirection;
                while (true)
                {
                    if (voxels.ContainsKey(scannedVoxel) && 
                        (voxels[scannedVoxel].colourIndex == voxel.colourIndex) && 
                        !voxels.ContainsKey(scannedVoxel + faceDirection) && 
                        !processedVoxels.Contains((scannedVoxel, faceDirection)))
                    {
                        if (scannedVoxel == corner3 + scanDirection)
                        {
                            break;
                        }
                        scannedVoxel += direction1 * (-1);
                    }
                    else
                    {
                        canExpand = false;
                        break;
                    }                       
                }
                if (canExpand)
                {
                    scannedVoxel = corner1 + scanDirection;
                    while (true)
                    {
                        processedVoxels.Add((scannedVoxel, faceDirection));

                        if(scannedVoxel == corner3 + scanDirection)
                        {
                            break;
                        }
                        scannedVoxel += direction1 * (-1);
                    }
                    corner1 += scanDirection;
                    corner3 += scanDirection;
                }
            }

            /// Draw Face

            int o = newVertices.Count;
            newVertices.Add(corner1 + FaceVertexOffsets[(int)voxelFace][0]);
            newVertices.Add(corner3 + FaceVertexOffsets[(int)voxelFace][1]);
            newVertices.Add(corner4 + FaceVertexOffsets[(int)voxelFace][2]);
            newVertices.Add(corner2 + FaceVertexOffsets[(int)voxelFace][3]);

            generateVoxelFaceUVs(newUV, voxel.colourIndex);

            int[] faceIndices = new int[6] { 0 + o, 1 + o, 2 + o, 2 + o, 3 + o, 0 + o };
            newTriangles.AddRange(faceIndices);
        }
    }
}