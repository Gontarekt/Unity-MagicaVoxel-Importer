using UnityEngine;
using System.Collections.Generic;
using System;
using UnityEngine.UIElements;
using System.Diagnostics;
using static UnityEngine.UI.GridLayoutGroup;
using static UnityEditor.PlayerSettings;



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
 * 34724 Mesh | 130 ms | Greedy-Meshing | Hard-Coded each face, all in one function.
 * 34724 Mesh | 61 ms | Greedy-Meshing | Encapsulated Greedy-Meshing logic for a face/direction into a function, face definitions & vertex offsets stored in static Read-only.
 1D Array & No Chunks
* 34724 Mesh | 15 ms | Culling-Meshing |
 */



// MUST be Serializable so that Importing voxel assets also stores a voxel array.
[System.Serializable] 
public struct Voxel
{
    /// CORE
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
    static readonly Vector3Int[][] PerpendicularDirections = new Vector3Int[][]
    {
        // Back // -Z
        new Vector3Int[]
        {
            new Vector3Int(1, 0, 0), // Direction 1
            new Vector3Int(0, 1, 0)  // Direction 2
        },
        // Front // +Z
        new Vector3Int[]
        {
            new Vector3Int(-1, 0, 0),
            new Vector3Int(0, 1, 0)  
        },
        // Right // +X
        new Vector3Int[]
        {
            new Vector3Int(0, -1, 0),
            new Vector3Int(0, 0, 1)  
        },
        // Left // -X
        new Vector3Int[]
        {
            new Vector3Int(0, 1, 0), 
            new Vector3Int(0, 0, 1)  
        },
        // Bottom // -Y
        new Vector3Int[]
        {
            new Vector3Int(-1, 0, 0),
            new Vector3Int(0, 0, 1)
        },
        // Top // +Y
        new Vector3Int[]
        {
            new Vector3Int(1, 0, 0),
            new Vector3Int(0, 0, 1)
        }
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

    /// VOXEL ARRAY HANDLING
    // Helpers for Storing 3D Positions in 1D Arrays

    public static Vector3Int ConvertArrayIndexToPosition(int index, Vector3Int modelSize)
    {
        int width = index / (modelSize.y * modelSize.z); // X
        int height = (index - (width * modelSize.y * modelSize.z)) / modelSize.z; // Y
        int depth = index - (width * modelSize.y * modelSize.z) - (height * modelSize.z); // Z
        return new Vector3Int(width, height, depth);
    }
    public static int ConvertPositionToArrayIndex(Vector3Int position, Vector3Int modelSize)
    {
        // x * height * depth   +   y * depth   +   z
        return (position.x * modelSize.y * modelSize.z) + (position.y * modelSize.z) + (position.z);
    }

    /// MESH HANDLING

    // Doesn't create vertices for internal/hidden voxels.
    // By storing position via the dictionary, I can quickly access / check for adjacent voxels.
    public static Mesh CalculateSimpleVoxelMesh(Dictionary<Vector3Int, Voxel> voxels)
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
            /// VERTICES, UVs & INDICES
            // Only draw a face if there isn't a voxel on that side.          
            // Back // -Z
            if (!voxels.ContainsKey(new Vector3Int(position.x, position.y, position.z - 1)))
            {
                generateVoxelFaceVertices(newVertices, newUV, newTriangles, position, voxel, VoxelFaces.Back);
            }
            // Front // +Z
            if (!voxels.ContainsKey(new Vector3Int(position.x, position.y, position.z + 1)))
            {
                generateVoxelFaceVertices(newVertices, newUV, newTriangles, position, voxel, VoxelFaces.Front);
            }
            // Right // +X
            if (!voxels.ContainsKey(new Vector3Int(position.x + 1, position.y, position.z)))
            {
                generateVoxelFaceVertices(newVertices, newUV, newTriangles, position, voxel, VoxelFaces.Right);
            }
            // Left // -X
            if (!voxels.ContainsKey(new Vector3Int(position.x - 1, position.y, position.z)))
            {
                generateVoxelFaceVertices(newVertices, newUV, newTriangles, position, voxel, VoxelFaces.Left);
            }
            // Bottom // -Y
            if (!voxels.ContainsKey(new Vector3Int(position.x, position.y - 1, position.z)))
            {
                generateVoxelFaceVertices(newVertices, newUV, newTriangles, position, voxel, VoxelFaces.Bottom);
            }
            // Top // +Y
            if (!voxels.ContainsKey(new Vector3Int(position.x, position.y + 1, position.z)))
            {
                generateVoxelFaceVertices(newVertices, newUV, newTriangles, position, voxel, VoxelFaces.Top);
            }

            voxelNum++;
        }
        
        if(newVertices.Count >= 65535)
        {
            // Allows up to 4 billion vertices, but may cause issues.
            // May be better to split up the mesh instead
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        }

        mesh.vertices  = newVertices.ToArray();
        mesh.uv        = newUV.ToArray();
        mesh.triangles = newTriangles.ToArray();

        mesh.RecalculateBounds();
        mesh.RecalculateNormals();

        stopwatch.Stop();
        UnityEngine.Debug.Log("Time to generate mesh: " + stopwatch.ElapsedMilliseconds + " ms");

        return mesh;
    }

    public static Mesh CalculateSimpleVoxelMesh(Voxel[] voxels, Vector3Int modelSize)
    {
        if (voxels == null) return null;

        Stopwatch stopwatch = new Stopwatch();
        stopwatch.Start();

        //// CREATE MESH

        var mesh                  = new Mesh { name = "VoxelMesh" };
        List<Vector3> newVertices = new List<Vector3>();
        List<Vector2> newUV       = new List<Vector2>();
        List<int> newTriangles    = new List<int>();

        for (int i = 0; i < voxels.Length; i++)
        {
            var voxel = voxels[i];
            if(voxel.colourIndex == 0) continue;

            Vector3Int position = ConvertArrayIndexToPosition(i, modelSize);
            /// VERTICES, UVs & INDICES
            // Only draw a face if there isn't a voxel on that side.
            // Back // -Z
            if (position.z == 0 || voxels[ConvertPositionToArrayIndex(position + FaceDirections[(int)VoxelFaces.Back], modelSize)].colourIndex == 0)
            {
                generateVoxelFaceVertices(newVertices, newUV, newTriangles, position, voxel, VoxelFaces.Back);
            }
            // Front // +Z
            if (position.z == modelSize.z - 1 || voxels[ConvertPositionToArrayIndex(position + FaceDirections[(int)VoxelFaces.Front], modelSize)].colourIndex == 0)
            {
                generateVoxelFaceVertices(newVertices, newUV, newTriangles, position, voxel, VoxelFaces.Front);
            }
            // Right // +X
            if (position.x == modelSize.x - 1 || voxels[ConvertPositionToArrayIndex(position + FaceDirections[(int)VoxelFaces.Right], modelSize)].colourIndex == 0)
            {
                generateVoxelFaceVertices(newVertices, newUV, newTriangles, position, voxel, VoxelFaces.Right);
            }
            // Left // -X
            if (position.x == 0 || voxels[ConvertPositionToArrayIndex(position + FaceDirections[(int)VoxelFaces.Left], modelSize)].colourIndex == 0)
            {
                generateVoxelFaceVertices(newVertices, newUV, newTriangles, position, voxel, VoxelFaces.Left);
            }
            // Bottom // -Y
            if (position.y == 0 || voxels[ConvertPositionToArrayIndex(position + FaceDirections[(int)VoxelFaces.Bottom], modelSize)].colourIndex == 0)
            {
                generateVoxelFaceVertices(newVertices, newUV, newTriangles, position, voxel, VoxelFaces.Bottom);
            }
            // Top // +Y
            if (position.y == modelSize.y - 1 || voxels[ConvertPositionToArrayIndex(position + FaceDirections[(int)VoxelFaces.Top], modelSize)].colourIndex == 0)
            {
                generateVoxelFaceVertices(newVertices, newUV, newTriangles, position, voxel, VoxelFaces.Top);
            }
        }

        if (newVertices.Count >= 65535)
        {
            // Allows up to 4 billion vertices, but may cause issues.
            // May be better to split up the mesh instead
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        }

        mesh.vertices  = newVertices.ToArray();
        mesh.uv        = newUV.ToArray();
        mesh.triangles = newTriangles.ToArray();

        mesh.RecalculateBounds();
        mesh.RecalculateNormals();

        stopwatch.Stop();
        UnityEngine.Debug.Log("Time to generate mesh: " + stopwatch.ElapsedMilliseconds + " ms");

        return mesh;
    }

    private static void generateVoxelFaceVertices(List<Vector3> newVertices, List<Vector2> newUV, List<int> newTriangles, Vector3Int position, Voxel voxel, VoxelFaces voxelFace)
    {
        int o = newVertices.Count; // Offset between indices for each face

        newVertices.Add(position + FaceVertexOffsets[(int)voxelFace][0]);
        newVertices.Add(position + FaceVertexOffsets[(int)voxelFace][1]);
        newVertices.Add(position + FaceVertexOffsets[(int)voxelFace][2]);
        newVertices.Add(position + FaceVertexOffsets[(int)voxelFace][3]);

        generateVoxelFaceUVs(newUV, voxel.colourIndex);
      
        int[] faceIndices = new int[6] { 0 + o, 1 + o, 2 + o, 2 + o, 3 + o, 0 + o };
        newTriangles.AddRange(faceIndices);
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

    // Uses Greedy Meshing Algorithm to calculate faces, merging adjacent faces to optimize vertex and triangle count.
    public static Mesh CalculateGreedyVoxelMesh(Dictionary<Vector3Int, Voxel> voxels)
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
            calculateGreedyMeshFace(newVertices, newUV, newTriangles, voxels, processedVoxels, position, voxel, VoxelFaces.Back);
            calculateGreedyMeshFace(newVertices, newUV, newTriangles, voxels, processedVoxels, position, voxel, VoxelFaces.Front);
            calculateGreedyMeshFace(newVertices, newUV, newTriangles, voxels, processedVoxels, position, voxel, VoxelFaces.Right);
            calculateGreedyMeshFace(newVertices, newUV, newTriangles, voxels, processedVoxels, position, voxel, VoxelFaces.Left);
            calculateGreedyMeshFace(newVertices, newUV, newTriangles, voxels, processedVoxels, position, voxel, VoxelFaces.Bottom);
            calculateGreedyMeshFace(newVertices, newUV, newTriangles, voxels, processedVoxels, position, voxel, VoxelFaces.Top);
        }

        if (newVertices.Count >= 65535)
        {
            // Allows up to 4 billion vertices, but may cause issues.
            // May be better to split up the mesh instead
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        }

        mesh.vertices  = newVertices.ToArray();
        mesh.uv        = newUV.ToArray();
        mesh.triangles = newTriangles.ToArray();

        mesh.RecalculateBounds();
        mesh.RecalculateNormals();

        stopwatch.Stop();
        UnityEngine.Debug.Log("Time to generate mesh: " + stopwatch.ElapsedMilliseconds + " ms");

        return mesh;
    }

    static private void calculateGreedyMeshFace(List<Vector3> newVertices, List<Vector2> newUV, List<int> newTriangles, Dictionary<Vector3Int, Voxel> voxels, HashSet<(Vector3Int position, Vector3Int direction)> processedVoxels, Vector3Int position, Voxel voxel, VoxelFaces voxelFace)
    {
        Vector3Int faceDirection = FaceDirections[((int)voxelFace)];
        // Check if Voxel is already part of a calculated face & if voxel face is concealed
        if (!processedVoxels.Contains((position, faceDirection)) && !voxels.ContainsKey(position + faceDirection))
        {
            // Get the perpendicular directions
            Vector3Int direction1 = PerpendicularDirections[(int)voxelFace][0];
            Vector3Int direction2 = PerpendicularDirections[(int)voxelFace][1];

            // Set Initial Corner Positions of Greedy Mesh Face to starting Voxel
            processedVoxels.Add((position, faceDirection));
            Vector3Int corner1 = position; // +U, -V
            Vector3Int corner2 = position; // +U, +V
            Vector3Int corner3 = position; // -U, -V
            Vector3Int corner4 = position; // -U, +V

            /// Expand Face to Adjacent Voxels

            greedyMeshHorizontalSweep(voxels, processedVoxels, voxel, direction1, faceDirection, ref corner1, ref corner2);
            greedyMeshHorizontalSweep(voxels, processedVoxels, voxel, direction1 * (-1), faceDirection, ref corner3, ref corner4);

            greedyMeshVerticalSweep(voxels, processedVoxels, voxel, direction1, direction2, faceDirection, ref corner2, ref corner4);
            greedyMeshVerticalSweep(voxels, processedVoxels, voxel, direction1, direction2 * (-1), faceDirection, ref corner1, ref corner3);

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

    static private void greedyMeshHorizontalSweep(Dictionary<Vector3Int, Voxel> voxels, HashSet<(Vector3Int position, Vector3Int direction)> processedVoxels, Voxel voxel, Vector3Int direction, Vector3Int faceDirection, ref Vector3Int corner1, ref Vector3Int corner2)
    {
        Vector3Int scanDirection = direction;
        corner1 += scanDirection;
        // Check scannedVoxel exists // Check voxel is of same texture // Check voxel isn't concealed
        while (voxels.ContainsKey(corner1) && (voxels[corner1].colourIndex == voxel.colourIndex) && !voxels.ContainsKey(corner1 + faceDirection) && !processedVoxels.Contains((corner1, faceDirection)))
        {
            processedVoxels.Add((corner1, faceDirection));
            corner1 += scanDirection;
        }
        corner1 -= scanDirection;
        corner2 = corner1;
    }
    static private void greedyMeshVerticalSweep(Dictionary<Vector3Int, Voxel> voxels, HashSet<(Vector3Int position, Vector3Int direction)> processedVoxels, Voxel voxel, Vector3Int horizontalDirection, Vector3Int scanDirection, Vector3Int faceDirection, ref Vector3Int corner1, ref Vector3Int corner2)
    {
        Vector3Int scannedVoxel  = new Vector3Int();
        bool canExpand           = true;
        while (canExpand)
        {
            // Start at one end of the face, expanding to the opposite corner.
            scannedVoxel = corner1 + scanDirection;
            while (true)
            {
                // Check Scanned Voxel exists // Check Scanned voxel is same Texture // Check Scanned Voxel isn't Concealed // Check Scanned Voxel hasn't already been processed
                if (voxels.ContainsKey(scannedVoxel) &&
                    (voxels[scannedVoxel].colourIndex == voxel.colourIndex) &&
                    !voxels.ContainsKey(scannedVoxel + faceDirection) &&
                    !processedVoxels.Contains((scannedVoxel, faceDirection)))
                {
                    // If sweep is complete / opposite end of face has been reached, confirm vertical expansion succeeded.
                    if (scannedVoxel == corner2 + scanDirection)
                    {
                        break;
                    }
                    // Sweep Horizontally to the opposite corner / end of the face.
                    scannedVoxel += horizontalDirection * (-1);
                }
                else
                {
                    // Expansion failed, one of the voxels was unsafe, stop expansion in this direction.
                    canExpand = false;
                    break;
                }
            }
            // If all voxels between the 2 corners are able to expand vertically, mark them as processed and move the corners up.
            if (canExpand)
            {
                scannedVoxel = corner1 + scanDirection;
                while (true)
                {
                    processedVoxels.Add((scannedVoxel, faceDirection));

                    if (scannedVoxel == corner2 + scanDirection)
                    {
                        break;
                    }
                    scannedVoxel += horizontalDirection * (-1);
                }
                corner1 += scanDirection;
                corner2 += scanDirection;
            }
        }
    }
}