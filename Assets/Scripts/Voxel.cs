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
    const int COLOUR_PALLETE_SIZE = 256; // This is the total size of Magicavoxel Colour Palletes.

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
        var colourOffset = 1.0f / COLOUR_PALLETE_SIZE;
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

        var mesh = new Mesh { name = "VoxelMesh" };
        List<Vector3> newVertices = new List<Vector3>();
        List<Vector2> newUV = new List<Vector2>();
        List<int> newTriangles = new List<int>();

        HashSet<(Vector3Int position, Vector3Int direction)> processedVoxels = new HashSet<(Vector3Int position, Vector3Int direction)>();
        int o = newVertices.Count; // Offset between voxels

        //// NOTE: Horrific code just so I could get it working.

        foreach (var (position, voxel) in voxels)
        {
            // Back // -Z
            Vector3Int faceDirection = new Vector3Int(0, 0, -1);
            //greedyMeshDirection(newVertices, newUV, newTriangles, voxels, processedVoxels, position, voxel, faceDirection);
            if (!processedVoxels.Contains((position, faceDirection)))
            {
                processedVoxels.Add((position, faceDirection));
                Vector3Int corner1 = position; // +X, -Y
                Vector3Int corner2 = position; // +X, +Y
                Vector3Int corner3 = position; // -X, -Y
                Vector3Int corner4 = position; // -X, +Y

                // Check if voxel face is concealed
                if (!voxels.ContainsKey(position + faceDirection))
                {
                    ///// Check Adjacent Voxels              
                    //// X                   
                    /// Corner 1 & 2 // +X
                    Vector3Int scanDirection = new Vector3Int(1, 0, 0);
                    corner1 += scanDirection;
                    // Check scannedVoxel exists // Check voxel is of same texture // Check voxel isn't concealed
                    while (voxels.ContainsKey(corner1) && (voxels[corner1].colourIndex == voxel.colourIndex) && !voxels.ContainsKey(corner1 + faceDirection) && !processedVoxels.Contains((corner1, faceDirection)))
                    {
                        processedVoxels.Add((corner1, faceDirection));
                        corner1 += scanDirection;
                    }
                    corner1 -= scanDirection;
                    corner2 = corner1;

                    /// Corner 3 & 4 // -X
                    scanDirection = new Vector3Int(-1, 0, 0);
                    corner3 += scanDirection;
                    while (voxels.ContainsKey(corner3) && (voxels[corner3].colourIndex == voxel.colourIndex) && !voxels.ContainsKey(corner3 + faceDirection) && !processedVoxels.Contains((corner3, faceDirection)))
                    {
                        processedVoxels.Add((corner3, faceDirection));
                        corner3 += scanDirection;
                    }
                    corner3 -= scanDirection;
                    corner4 = corner3;

                    //// Y                    
                    /// Corner 2 & 4 // +Y
                    scanDirection = new Vector3Int(0, 1, 0);
                    int startVoxelX = corner2.x < corner4.x ? corner2.x : corner4.x;
                    int width = Math.Abs(corner4.x - corner2.x) + 1;
                    Vector3Int scannedVoxel = new Vector3Int(startVoxelX, corner2.y + 1, corner2.z);
                    bool canExpand = true;
                    while (canExpand)
                    {
                        scannedVoxel.x = startVoxelX;
                        for (int i = 0; i < width; i++)
                        {
                            if (voxels.ContainsKey(scannedVoxel) && (voxels[scannedVoxel].colourIndex == voxel.colourIndex) && !voxels.ContainsKey(scannedVoxel + faceDirection) && !processedVoxels.Contains((scannedVoxel, faceDirection)))
                            {
                                scannedVoxel.x++;
                            }
                            else
                            {
                                canExpand = false;
                                break;
                            }
                        }
                        if (canExpand)
                        {
                            scannedVoxel.x = startVoxelX;
                            for (int i = 0; i < width; i++)
                            {
                                processedVoxels.Add((scannedVoxel, faceDirection));

                                scannedVoxel.x++;
                            }
                            corner2.y = scannedVoxel.y;
                            corner4.y = scannedVoxel.y;

                            scannedVoxel += scanDirection;
                        }
                    }

                    /// Corner 1 & 3 // -Y
                    scanDirection = new Vector3Int(0, -1, 0);
                    startVoxelX = corner1.x < corner3.x ? corner1.x : corner3.x;
                    width = Math.Abs(corner3.x - corner1.x) + 1;
                    scannedVoxel = new Vector3Int(startVoxelX, corner1.y - 1, corner1.z);
                    canExpand = true;
                    while (canExpand)
                    {
                        scannedVoxel.x = startVoxelX;
                        for (int i = 0; i < width; i++)
                        {
                            if (voxels.ContainsKey(scannedVoxel) && (voxels[scannedVoxel].colourIndex == voxel.colourIndex) && !voxels.ContainsKey(scannedVoxel + faceDirection) && !processedVoxels.Contains((scannedVoxel, faceDirection)))
                            {
                                scannedVoxel.x++;
                            }
                            else
                            {
                                canExpand = false;
                                break;
                            }
                        }
                        if (canExpand)
                        {
                            scannedVoxel.x = startVoxelX;
                            for (int i = 0; i < width; i++)
                            {
                                processedVoxels.Add((scannedVoxel, faceDirection));

                                scannedVoxel.x++;
                            }
                            corner1.y = scannedVoxel.y;
                            corner3.y = scannedVoxel.y;

                            scannedVoxel += scanDirection;
                        }
                    }

                    /// Draw Face
                    o = newVertices.Count;
                    newVertices.Add(new Vector3(corner1.x + 0.5f, corner1.y - 0.5f, corner1.z - 0.5f));
                    newVertices.Add(new Vector3(corner3.x - 0.5f, corner3.y - 0.5f, corner3.z - 0.5f));
                    newVertices.Add(new Vector3(corner4.x - 0.5f, corner4.y + 0.5f, corner4.z - 0.5f));
                    newVertices.Add(new Vector3(corner2.x + 0.5f, corner2.y + 0.5f, corner2.z - 0.5f));

                    generateVoxelFaceUVs(newUV, voxel.colourIndex);

                    int[] faceIndices = new int[6] { 0 + o, 1 + o, 2 + o, 2 + o, 3 + o, 0 + o };
                    newTriangles.AddRange(faceIndices);
                }
            }

            // Front // +Z
            faceDirection = new Vector3Int(0, 0, 1);
            if (!processedVoxels.Contains((position, faceDirection)))
            {
                processedVoxels.Add((position, faceDirection));
                Vector3Int corner1 = position; // +X, -Y
                Vector3Int corner2 = position; // +X, +Y
                Vector3Int corner3 = position; // -X, -Y
                Vector3Int corner4 = position; // -X, +Y

                // Check if voxel face is concealed
                if (!voxels.ContainsKey(position + faceDirection))
                {
                    ///// Check Adjacent Voxels              
                    //// X                   
                    /// Corner 1 & 2 // +X
                    Vector3Int scanDirection = new Vector3Int(1, 0, 0);
                    corner1 += scanDirection;
                    // Check scannedVoxel exists // Check voxel is of same texture // Check voxel isn't concealed
                    while (voxels.ContainsKey(corner1) && (voxels[corner1].colourIndex == voxel.colourIndex) && !voxels.ContainsKey(corner1 + faceDirection) && !processedVoxels.Contains((corner1, faceDirection)))
                    {
                        processedVoxels.Add((corner1, faceDirection));
                        corner1 += scanDirection;
                    }
                    corner1 -= scanDirection;
                    corner2 = corner1;

                    /// Corner 3 & 4 // -X
                    scanDirection = new Vector3Int(-1, 0, 0);
                    corner3 += scanDirection;
                    while (voxels.ContainsKey(corner3) && (voxels[corner3].colourIndex == voxel.colourIndex) && !voxels.ContainsKey(corner3 + faceDirection) && !processedVoxels.Contains((corner3, faceDirection)))
                    {
                        processedVoxels.Add((corner3, faceDirection));
                        corner3 += scanDirection;
                    }
                    corner3 -= scanDirection;
                    corner4 = corner3;

                    //// Y                    
                    /// Corner 2 & 4 // +Y
                    scanDirection = new Vector3Int(0, 1, 0);
                    int startVoxelX = corner2.x < corner4.x ? corner2.x : corner4.x;
                    int width = Math.Abs(corner4.x - corner2.x) + 1;
                    Vector3Int scannedVoxel = new Vector3Int(startVoxelX, corner2.y + 1, corner2.z);
                    bool canExpand = true;
                    while (canExpand)
                    {
                        scannedVoxel.x = startVoxelX;
                        for (int i = 0; i < width; i++)
                        {
                            if (voxels.ContainsKey(scannedVoxel) && (voxels[scannedVoxel].colourIndex == voxel.colourIndex) && !voxels.ContainsKey(scannedVoxel + faceDirection) && !processedVoxels.Contains((scannedVoxel, faceDirection)))
                            {
                                scannedVoxel.x++;
                            }
                            else
                            {
                                canExpand = false;
                                break;
                            }
                        }
                        if (canExpand)
                        {
                            scannedVoxel.x = startVoxelX;
                            for (int i = 0; i < width; i++)
                            {
                                processedVoxels.Add((scannedVoxel, faceDirection));

                                scannedVoxel.x++;
                            }
                            corner2.y = scannedVoxel.y;
                            corner4.y = scannedVoxel.y;

                            scannedVoxel += scanDirection;
                        }
                    }

                    /// Corner 1 & 3 // -Y
                    scanDirection = new Vector3Int(0, -1, 0);
                    startVoxelX = corner1.x < corner3.x ? corner1.x : corner3.x;
                    width = Math.Abs(corner3.x - corner1.x) + 1;
                    scannedVoxel = new Vector3Int(startVoxelX, corner1.y - 1, corner1.z);
                    canExpand = true;
                    while (canExpand)
                    {
                        scannedVoxel.x = startVoxelX;
                        for (int i = 0; i < width; i++)
                        {
                            if (voxels.ContainsKey(scannedVoxel) && (voxels[scannedVoxel].colourIndex == voxel.colourIndex) && !voxels.ContainsKey(scannedVoxel + faceDirection) && !processedVoxels.Contains((scannedVoxel, faceDirection)))
                            {
                                scannedVoxel.x++;
                            }
                            else
                            {
                                canExpand = false;
                                break;
                            }
                        }
                        if (canExpand)
                        {
                            scannedVoxel.x = startVoxelX;
                            for (int i = 0; i < width; i++)
                            {
                                processedVoxels.Add((scannedVoxel, faceDirection));

                                scannedVoxel.x++;
                            }
                            corner1.y = scannedVoxel.y;
                            corner3.y = scannedVoxel.y;

                            scannedVoxel += scanDirection;
                        }
                    }

                    /// Draw Face

                    o = newVertices.Count;
                    newVertices.Add(new Vector3(corner1.x + 0.5f, corner1.y - 0.5f, corner1.z + 0.5f));
                    newVertices.Add(new Vector3(corner3.x - 0.5f, corner3.y - 0.5f, corner3.z + 0.5f));
                    newVertices.Add(new Vector3(corner4.x - 0.5f, corner4.y + 0.5f, corner4.z + 0.5f));
                    newVertices.Add(new Vector3(corner2.x + 0.5f, corner2.y + 0.5f, corner2.z + 0.5f));

                    generateVoxelFaceUVs(newUV, voxel.colourIndex);

                    int[] faceIndices = new int[6] { 2 + o, 1 + o, 0 + o, 0 + o, 3 + o, 2 + o };
                    newTriangles.AddRange(faceIndices);
                }
            }

            // Right // +X
            faceDirection = new Vector3Int(1, 0, 0);
            if (!processedVoxels.Contains((position, faceDirection)))
            {
                processedVoxels.Add((position, faceDirection));
                Vector3Int corner1 = position; // +X, -Y
                Vector3Int corner2 = position; // +X, +Y
                Vector3Int corner3 = position; // -X, -Y
                Vector3Int corner4 = position; // -X, +Y

                // Check if voxel face is concealed
                if (!voxels.ContainsKey(position + faceDirection))
                {
                    ///// Check Adjacent Voxels              
                    //// X                   
                    /// Corner 1 & 2 // +X
                    Vector3Int scanDirection = new Vector3Int(0, 0, 1);
                    corner1 += scanDirection;
                    // Check scannedVoxel exists // Check voxel is of same texture // Check voxel isn't concealed
                    while (voxels.ContainsKey(corner1) && (voxels[corner1].colourIndex == voxel.colourIndex) && !voxels.ContainsKey(corner1 + faceDirection) && !processedVoxels.Contains((corner1, faceDirection)))
                    {
                        processedVoxels.Add((corner1, faceDirection));
                        corner1 += scanDirection;
                    }
                    corner1 -= scanDirection;
                    corner2 = corner1;

                    /// Corner 3 & 4 // -X
                    scanDirection = new Vector3Int(0, 0, -1);
                    corner3 += scanDirection;
                    while (voxels.ContainsKey(corner3) && (voxels[corner3].colourIndex == voxel.colourIndex) && !voxels.ContainsKey(corner3 + faceDirection) && !processedVoxels.Contains((corner3, faceDirection)))
                    {
                        processedVoxels.Add((corner3, faceDirection));
                        corner3 += scanDirection;
                    }
                    corner3 -= scanDirection;
                    corner4 = corner3;

                    //// Y                    
                    /// Corner 2 & 4 // +Y
                    scanDirection = new Vector3Int(0, 1, 0);
                    int startVoxelZ = corner2.z < corner4.z ? corner2.z : corner4.z;
                    int width = Math.Abs(corner4.z - corner2.z) + 1;
                    Vector3Int scannedVoxel = new Vector3Int(corner2.x, corner2.y + 1, startVoxelZ);
                    bool canExpand = true;
                    while (canExpand)
                    {
                        scannedVoxel.z = startVoxelZ;
                        for (int i = 0; i < width; i++)
                        {
                            if (voxels.ContainsKey(scannedVoxel) && (voxels[scannedVoxel].colourIndex == voxel.colourIndex) && !voxels.ContainsKey(scannedVoxel + faceDirection) && !processedVoxels.Contains((scannedVoxel, faceDirection)))
                            {
                                scannedVoxel.z++;
                            }
                            else
                            {
                                canExpand = false;
                                break;
                            }
                        }
                        if (canExpand)
                        {
                            scannedVoxel.z = startVoxelZ;
                            for (int i = 0; i < width; i++)
                            {
                                processedVoxels.Add((scannedVoxel, faceDirection));

                                scannedVoxel.z++;
                            }
                            corner2.y = scannedVoxel.y;
                            corner4.y = scannedVoxel.y;

                            scannedVoxel += scanDirection;
                        }
                    }

                    /// Corner 1 & 3 // -Y
                    scanDirection = new Vector3Int(0, -1, 0);
                    startVoxelZ = corner1.z < corner3.z ? corner1.z : corner3.z;
                    width = Math.Abs(corner3.z - corner1.z) + 1;
                    scannedVoxel = new Vector3Int(corner1.x, corner1.y - 1, startVoxelZ);
                    canExpand = true;
                    while (canExpand)
                    {
                        scannedVoxel.z = startVoxelZ;
                        for (int i = 0; i < width; i++)
                        {
                            if (voxels.ContainsKey(scannedVoxel) && (voxels[scannedVoxel].colourIndex == voxel.colourIndex) && !voxels.ContainsKey(scannedVoxel + faceDirection) && !processedVoxels.Contains((scannedVoxel, faceDirection)))
                            {
                                scannedVoxel.z++;
                            }
                            else
                            {
                                canExpand = false;
                                break;
                            }
                        }
                        if (canExpand)
                        {
                            scannedVoxel.z = startVoxelZ;
                            for (int i = 0; i < width; i++)
                            {
                                processedVoxels.Add((scannedVoxel, faceDirection));

                                scannedVoxel.z++;
                            }
                            corner1.y = scannedVoxel.y;
                            corner3.y = scannedVoxel.y;

                            scannedVoxel += scanDirection;
                        }
                    }

                    /// Draw Face

                    o = newVertices.Count;
                    newVertices.Add(new Vector3(corner1.x + 0.5f, corner1.y - 0.5f, corner1.z + 0.5f));
                    newVertices.Add(new Vector3(corner3.x + 0.5f, corner3.y - 0.5f, corner3.z - 0.5f));
                    newVertices.Add(new Vector3(corner4.x + 0.5f, corner4.y + 0.5f, corner4.z - 0.5f));
                    newVertices.Add(new Vector3(corner2.x + 0.5f, corner2.y + 0.5f, corner2.z + 0.5f));

                    generateVoxelFaceUVs(newUV, voxel.colourIndex);

                    int[] faceIndices = new int[6] { 0 + o, 1 + o, 2 + o, 2 + o, 3 + o, 0 + o };
                    newTriangles.AddRange(faceIndices);
                }
            }

            // Left // -X
            faceDirection = new Vector3Int(-1, 0, 0);
            if (!processedVoxels.Contains((position, faceDirection)))
            {
                processedVoxels.Add((position, faceDirection));
                Vector3Int corner1 = position; // +X, -Y
                Vector3Int corner2 = position; // +X, +Y
                Vector3Int corner3 = position; // -X, -Y
                Vector3Int corner4 = position; // -X, +Y

                // Check if voxel face is concealed
                if (!voxels.ContainsKey(position + faceDirection))
                {
                    ///// Check Adjacent Voxels              
                    //// X                   
                    /// Corner 1 & 2 // +X
                    Vector3Int scanDirection = new Vector3Int(0, 0, 1);
                    corner1 += scanDirection;
                    // Check scannedVoxel exists // Check voxel is of same texture // Check voxel isn't concealed
                    while (voxels.ContainsKey(corner1) && (voxels[corner1].colourIndex == voxel.colourIndex) && !voxels.ContainsKey(corner1 + faceDirection) && !processedVoxels.Contains((corner1, faceDirection)))
                    {
                        processedVoxels.Add((corner1, faceDirection));
                        corner1 += scanDirection;
                    }
                    corner1 -= scanDirection;
                    corner2 = corner1;

                    /// Corner 3 & 4 // -X
                    scanDirection = new Vector3Int(0, 0, -1);
                    corner3 += scanDirection;
                    while (voxels.ContainsKey(corner3) && (voxels[corner3].colourIndex == voxel.colourIndex) && !voxels.ContainsKey(corner3 + faceDirection) && !processedVoxels.Contains((corner3, faceDirection)))
                    {
                        processedVoxels.Add((corner3, faceDirection));
                        corner3 += scanDirection;
                    }
                    corner3 -= scanDirection;
                    corner4 = corner3;

                    //// Y                    
                    /// Corner 2 & 4 // +Y
                    scanDirection = new Vector3Int(0, 1, 0);
                    int startVoxelZ = corner2.z < corner4.z ? corner2.z : corner4.z;
                    int width = Math.Abs(corner4.z - corner2.z) + 1;
                    Vector3Int scannedVoxel = new Vector3Int(corner2.x, corner2.y + 1, startVoxelZ);
                    bool canExpand = true;
                    while (canExpand)
                    {
                        scannedVoxel.z = startVoxelZ;
                        for (int i = 0; i < width; i++)
                        {
                            if (voxels.ContainsKey(scannedVoxel) && (voxels[scannedVoxel].colourIndex == voxel.colourIndex) && !voxels.ContainsKey(scannedVoxel + faceDirection) && !processedVoxels.Contains((scannedVoxel, faceDirection)))
                            {
                                scannedVoxel.z++;
                            }
                            else
                            {
                                canExpand = false;
                                break;
                            }
                        }
                        if (canExpand)
                        {
                            scannedVoxel.z = startVoxelZ;
                            for (int i = 0; i < width; i++)
                            {
                                processedVoxels.Add((scannedVoxel, faceDirection));

                                scannedVoxel.z++;
                            }
                            corner2.y = scannedVoxel.y;
                            corner4.y = scannedVoxel.y;

                            scannedVoxel += scanDirection;
                        }
                    }

                    /// Corner 1 & 3 // -Y
                    scanDirection = new Vector3Int(0, -1, 0);
                    startVoxelZ = corner1.z < corner3.z ? corner1.z : corner3.z;
                    width = Math.Abs(corner3.z - corner1.z) + 1;
                    scannedVoxel = new Vector3Int(corner1.x, corner1.y - 1, startVoxelZ);
                    canExpand = true;
                    while (canExpand)
                    {
                        scannedVoxel.z = startVoxelZ;
                        for (int i = 0; i < width; i++)
                        {
                            if (voxels.ContainsKey(scannedVoxel) && (voxels[scannedVoxel].colourIndex == voxel.colourIndex) && !voxels.ContainsKey(scannedVoxel + faceDirection) && !processedVoxels.Contains((scannedVoxel, faceDirection)))
                            {
                                scannedVoxel.z++;
                            }
                            else
                            {
                                canExpand = false;
                                break;
                            }
                        }
                        if (canExpand)
                        {
                            scannedVoxel.z = startVoxelZ;
                            for (int i = 0; i < width; i++)
                            {
                                processedVoxels.Add((scannedVoxel, faceDirection));

                                scannedVoxel.z++;
                            }
                            corner1.y = scannedVoxel.y;
                            corner3.y = scannedVoxel.y;

                            scannedVoxel += scanDirection;
                        }
                    }

                    /// Draw Face

                    o = newVertices.Count;
                    newVertices.Add(new Vector3(corner1.x - 0.5f, corner1.y - 0.5f, corner1.z + 0.5f));
                    newVertices.Add(new Vector3(corner3.x - 0.5f, corner3.y - 0.5f, corner3.z - 0.5f));
                    newVertices.Add(new Vector3(corner4.x - 0.5f, corner4.y + 0.5f, corner4.z - 0.5f));
                    newVertices.Add(new Vector3(corner2.x - 0.5f, corner2.y + 0.5f, corner2.z + 0.5f));

                    generateVoxelFaceUVs(newUV, voxel.colourIndex);

                    int[] faceIndices = new int[6] { 2 + o, 1 + o, 0 + o, 0 + o, 3 + o, 2 + o };
                    newTriangles.AddRange(faceIndices);
                }
            }

            // Bottom // -Y
            faceDirection = new Vector3Int(0, -1, 0);
            if (!processedVoxels.Contains((position, faceDirection)))
            {
                processedVoxels.Add((position, faceDirection));
                Vector3Int corner1 = position; // +X, -Y
                Vector3Int corner2 = position; // +X, +Y
                Vector3Int corner3 = position; // -X, -Y
                Vector3Int corner4 = position; // -X, +Y

                // Check if voxel face is concealed
                if (!voxels.ContainsKey(position + faceDirection))
                {
                    ///// Check Adjacent Voxels              
                    //// X                   
                    /// Corner 1 & 2 // +X
                    Vector3Int scanDirection = new Vector3Int(0, 0, 1);
                    corner1 += scanDirection;
                    // Check scannedVoxel exists // Check voxel is of same texture // Check voxel isn't concealed
                    while (voxels.ContainsKey(corner1) && (voxels[corner1].colourIndex == voxel.colourIndex) && !voxels.ContainsKey(corner1 + faceDirection) && !processedVoxels.Contains((corner1, faceDirection)))
                    {
                        processedVoxels.Add((corner1, faceDirection));
                        corner1 += scanDirection;
                    }
                    corner1 -= scanDirection;
                    corner2 = corner1;

                    /// Corner 3 & 4 // -X
                    scanDirection = new Vector3Int(0, 0, -1);
                    corner3 += scanDirection;
                    while (voxels.ContainsKey(corner3) && (voxels[corner3].colourIndex == voxel.colourIndex) && !voxels.ContainsKey(corner3 + faceDirection) && !processedVoxels.Contains((corner3, faceDirection)))
                    {
                        processedVoxels.Add((corner3, faceDirection));
                        corner3 += scanDirection;
                    }
                    corner3 -= scanDirection;
                    corner4 = corner3;

                    //// Y                    
                    /// Corner 2 & 4 // +Y
                    scanDirection = new Vector3Int(1, 0, 0);
                    int startVoxelZ = corner2.z < corner4.z ? corner2.z : corner4.z;
                    int width = Math.Abs(corner4.z - corner2.z) + 1;
                    Vector3Int scannedVoxel = new Vector3Int(corner2.x + 1, corner2.y, startVoxelZ);
                    bool canExpand = true;
                    while (canExpand)
                    {
                        scannedVoxel.z = startVoxelZ;
                        for (int i = 0; i < width; i++)
                        {
                            if (voxels.ContainsKey(scannedVoxel) && (voxels[scannedVoxel].colourIndex == voxel.colourIndex) && !voxels.ContainsKey(scannedVoxel + faceDirection) && !processedVoxels.Contains((scannedVoxel, faceDirection)))
                            {
                                scannedVoxel.z++;
                            }
                            else
                            {
                                canExpand = false;
                                break;
                            }
                        }
                        if (canExpand)
                        {
                            scannedVoxel.z = startVoxelZ;
                            for (int i = 0; i < width; i++)
                            {
                                processedVoxels.Add((scannedVoxel, faceDirection));

                                scannedVoxel.z++;
                            }
                            corner2.x = scannedVoxel.x;
                            corner4.x = scannedVoxel.x;

                            scannedVoxel += scanDirection;
                        }
                    }

                    /// Corner 1 & 3 // -Y
                    scanDirection = new Vector3Int(-1, 0, 0);
                    startVoxelZ = corner1.z < corner3.z ? corner1.z : corner3.z;
                    width = Math.Abs(corner3.z - corner1.z) + 1;
                    scannedVoxel = new Vector3Int(corner1.x - 1, corner1.y, startVoxelZ);
                    canExpand = true;
                    while (canExpand)
                    {
                        scannedVoxel.z = startVoxelZ;
                        for (int i = 0; i < width; i++)
                        {
                            if (voxels.ContainsKey(scannedVoxel) && (voxels[scannedVoxel].colourIndex == voxel.colourIndex) && !voxels.ContainsKey(scannedVoxel + faceDirection) && !processedVoxels.Contains((scannedVoxel, faceDirection)))
                            {
                                scannedVoxel.z++;
                            }
                            else
                            {
                                canExpand = false;
                                break;
                            }
                        }
                        if (canExpand)
                        {
                            scannedVoxel.z = startVoxelZ;
                            for (int i = 0; i < width; i++)
                            {
                                processedVoxels.Add((scannedVoxel, faceDirection));

                                scannedVoxel.z++;
                            }
                            corner1.x = scannedVoxel.x;
                            corner3.x = scannedVoxel.x;

                            scannedVoxel += scanDirection;
                        }
                    }

                    /// Draw Face

                    o = newVertices.Count;
                    newVertices.Add(new Vector3(corner1.x - 0.5f, corner1.y - 0.5f, corner1.z + 0.5f));
                    newVertices.Add(new Vector3(corner3.x - 0.5f, corner3.y - 0.5f, corner3.z - 0.5f));
                    newVertices.Add(new Vector3(corner4.x + 0.5f, corner4.y - 0.5f, corner4.z - 0.5f));
                    newVertices.Add(new Vector3(corner2.x + 0.5f, corner2.y - 0.5f, corner2.z + 0.5f));

                    generateVoxelFaceUVs(newUV, voxel.colourIndex);

                    int[] faceIndices = new int[6] { 0 + o, 1 + o, 2 + o, 2 + o, 3 + o, 0 + o };
                    newTriangles.AddRange(faceIndices);
                }
            }

            // Top // +Y
            faceDirection = new Vector3Int(0, 1, 0);
            if (!processedVoxels.Contains((position, faceDirection)))
            {
                processedVoxels.Add((position, faceDirection));
                Vector3Int corner1 = position; // +X, -Y
                Vector3Int corner2 = position; // +X, +Y
                Vector3Int corner3 = position; // -X, -Y
                Vector3Int corner4 = position; // -X, +Y

                // Check if voxel face is concealed
                if (!voxels.ContainsKey(position + faceDirection))
                {
                    ///// Check Adjacent Voxels              
                    //// X                   
                    /// Corner 1 & 2 // +X
                    Vector3Int scanDirection = new Vector3Int(0, 0, 1);
                    corner1 += scanDirection;
                    // Check scannedVoxel exists // Check voxel is of same texture // Check voxel isn't concealed
                    while (voxels.ContainsKey(corner1) && (voxels[corner1].colourIndex == voxel.colourIndex) && !voxels.ContainsKey(corner1 + faceDirection) && !processedVoxels.Contains((corner1, faceDirection)))
                    {
                        processedVoxels.Add((corner1, faceDirection));
                        corner1 += scanDirection;
                    }
                    corner1 -= scanDirection;
                    corner2 = corner1;

                    /// Corner 3 & 4 // -X
                    scanDirection = new Vector3Int(0, 0, -1);
                    corner3 += scanDirection;
                    while (voxels.ContainsKey(corner3) && (voxels[corner3].colourIndex == voxel.colourIndex) && !voxels.ContainsKey(corner3 + faceDirection) && !processedVoxels.Contains((corner3, faceDirection)))
                    {
                        processedVoxels.Add((corner3, faceDirection));
                        corner3 += scanDirection;
                    }
                    corner3 -= scanDirection;
                    corner4 = corner3;

                    //// Y                    
                    /// Corner 2 & 4 // +Y
                    scanDirection = new Vector3Int(1, 0, 0);
                    int startVoxelZ = corner2.z < corner4.z ? corner2.z : corner4.z;
                    int width = Math.Abs(corner4.z - corner2.z) + 1;
                    Vector3Int scannedVoxel = new Vector3Int(corner2.x + 1, corner2.y, startVoxelZ);
                    bool canExpand = true;
                    while (canExpand)
                    {
                        scannedVoxel.z = startVoxelZ;
                        for (int i = 0; i < width; i++)
                        {
                            if (voxels.ContainsKey(scannedVoxel) && (voxels[scannedVoxel].colourIndex == voxel.colourIndex) && !voxels.ContainsKey(scannedVoxel + faceDirection) && !processedVoxels.Contains((scannedVoxel, faceDirection)))
                            {
                                scannedVoxel.z++;
                            }
                            else
                            {
                                canExpand = false;
                                break;
                            }
                        }
                        if (canExpand)
                        {
                            scannedVoxel.z = startVoxelZ;
                            for (int i = 0; i < width; i++)
                            {
                                processedVoxels.Add((scannedVoxel, faceDirection));

                                scannedVoxel.z++;
                            }
                            corner2.x = scannedVoxel.x;
                            corner4.x = scannedVoxel.x;

                            scannedVoxel += scanDirection;
                        }
                    }

                    /// Corner 1 & 3 // -Y
                    scanDirection = new Vector3Int(-1, 0, 0);
                    startVoxelZ = corner1.z < corner3.z ? corner1.z : corner3.z;
                    width = Math.Abs(corner3.z - corner1.z) + 1;
                    scannedVoxel = new Vector3Int(corner1.x - 1, corner1.y, startVoxelZ);
                    canExpand = true;
                    while (canExpand)
                    {
                        scannedVoxel.z = startVoxelZ;
                        for (int i = 0; i < width; i++)
                        {
                            if (voxels.ContainsKey(scannedVoxel) && (voxels[scannedVoxel].colourIndex == voxel.colourIndex) && !voxels.ContainsKey(scannedVoxel + faceDirection) && !processedVoxels.Contains((scannedVoxel, faceDirection)))
                            {
                                scannedVoxel.z++;
                            }
                            else
                            {
                                canExpand = false;
                                break;
                            }
                        }
                        if (canExpand)
                        {
                            scannedVoxel.z = startVoxelZ;
                            for (int i = 0; i < width; i++)
                            {
                                processedVoxels.Add((scannedVoxel, faceDirection));

                                scannedVoxel.z++;
                            }
                            corner1.x = scannedVoxel.x;
                            corner3.x = scannedVoxel.x;

                            scannedVoxel += scanDirection;
                        }
                    }

                    /// Draw Face

                    o = newVertices.Count;
                    newVertices.Add(new Vector3(corner1.x - 0.5f, corner1.y + 0.5f, corner1.z + 0.5f));
                    newVertices.Add(new Vector3(corner3.x - 0.5f, corner3.y + 0.5f, corner3.z - 0.5f));
                    newVertices.Add(new Vector3(corner4.x + 0.5f, corner4.y + 0.5f, corner4.z - 0.5f));
                    newVertices.Add(new Vector3(corner2.x + 0.5f, corner2.y + 0.5f, corner2.z + 0.5f));

                    generateVoxelFaceUVs(newUV, voxel.colourIndex);

                    int[] faceIndices = new int[6] { 2 + o, 1 + o, 0 + o, 0 + o, 3 + o, 2 + o };
                    newTriangles.AddRange(faceIndices);
                }
            }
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

    //// WIP
    static private void greedyMeshDirection(List<Vector3> newVertices, List<Vector2> newUV, List<int> newTriangles, Dictionary<Vector3Int, Voxel> voxels, HashSet<(Vector3Int position, Vector3Int direction)> processedVoxels, Vector3Int position, Voxel voxel, Vector3Int faceDirection)
    {
        if (!processedVoxels.Contains((position, faceDirection)))
        {
            // Get the perpendicular directions
            Vector3Int direction1 = new Vector3Int(0,0,0);
            Vector3Int direction2 = new Vector3Int(0,0,0);
            if (faceDirection.x != 0) { direction1.y = 1; direction2.z = 1; }
            else if (faceDirection.y != 0) { direction1.x = 1; direction2.z = 1; }
            else if (faceDirection.z < 0) { direction1.x = 1; ; direction2.y = 1; }
            else { direction1.x = -1; direction2.y = -1; }

            processedVoxels.Add((position, faceDirection));
            Vector3Int corner1 = position; // +X, -Y
            Vector3Int corner2 = position; // +X, +Y
            Vector3Int corner3 = position; // -X, -Y
            Vector3Int corner4 = position; // -X, +Y

            // Check if voxel face is concealed
            if (!voxels.ContainsKey(position + faceDirection))
            {
                ///// Check Adjacent Voxels              
                //// X                   
                /// Corner 1 & 2 // +X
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

                /// Corner 3 & 4 // -X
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
                /// Corner 2 & 4 // +Y
                scanDirection           = direction2;
                Vector3Int scannedVoxel = corner2 + scanDirection;
                bool canExpand          = true;
                int loops               = 1;
                while (canExpand)
                {
                    scannedVoxel = corner2 + (scanDirection * loops);
                    while (scannedVoxel != ((corner4 + (scanDirection * loops)) + (direction1 * (-1))))
                    {
                        if (voxels.ContainsKey(scannedVoxel) && 
                            (voxels[scannedVoxel].colourIndex == voxel.colourIndex) && 
                            !voxels.ContainsKey(scannedVoxel + faceDirection) && 
                            !processedVoxels.Contains((scannedVoxel, faceDirection)))
                        {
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
                        scannedVoxel = corner2 + (scanDirection * loops);
                        while (scannedVoxel != ((corner4 + (scanDirection * loops)) + (direction1 * (-1))))
                        {
                            processedVoxels.Add((scannedVoxel, faceDirection));

                            scannedVoxel += direction1 * (-1);
                        }
                        corner2 += scanDirection * loops;
                        corner4 += scanDirection * loops;
                    }

                    loops++;
                }

                /// Corner 1 & 3 // -Y
                scanDirection = direction2 * (-1);
                scannedVoxel  = corner1 + scanDirection;
                canExpand     = true;
                loops         = 1;
                while (canExpand)
                {                  
                    scannedVoxel = corner1 + (scanDirection * loops);
                    while (scannedVoxel != ((corner3 + (scanDirection * loops)) + (direction1 * (-1))))
                    {
                        if (voxels.ContainsKey(scannedVoxel) && 
                            (voxels[scannedVoxel].colourIndex == voxel.colourIndex) && 
                            !voxels.ContainsKey(scannedVoxel + faceDirection) && 
                            !processedVoxels.Contains((scannedVoxel, faceDirection)))
                        {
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
                        scannedVoxel = corner1 + (scanDirection * loops);
                        while (scannedVoxel != ((corner3 + (scanDirection * loops)) + (direction1 * (-1))))
                        {
                            processedVoxels.Add((scannedVoxel, faceDirection));

                            scannedVoxel += direction1 * (-1);
                        }
                        corner1 += scanDirection * loops;
                        corner3 += scanDirection * loops;
                    }

                    loops++;
                }

                /// Draw Face

                int o = newVertices.Count;
                newVertices.Add(new Vector3(corner1.x + 0.5f, corner1.y - 0.5f, corner1.z - 0.5f));
                newVertices.Add(new Vector3(corner3.x - 0.5f, corner3.y - 0.5f, corner3.z - 0.5f));
                newVertices.Add(new Vector3(corner4.x - 0.5f, corner4.y + 0.5f, corner4.z - 0.5f));
                newVertices.Add(new Vector3(corner2.x + 0.5f, corner2.y + 0.5f, corner2.z - 0.5f));

                generateVoxelFaceUVs(newUV, voxel.colourIndex);

                int[] faceIndices = new int[6] { 0 + o, 1 + o, 2 + o, 2 + o, 3 + o, 0 + o };
                newTriangles.AddRange(faceIndices);
            }
        }
    }
}