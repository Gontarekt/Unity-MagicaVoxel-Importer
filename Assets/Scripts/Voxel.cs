using UnityEngine;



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
    public static Mesh CalculateMesh(Voxel[] voxels)
    {
        if (voxels == null) return null;

        //// CREATE MESH

        var mesh = new Mesh { name = "VoxelMesh" };

        foreach (Voxel voxel in voxels)
        {

        }

        return mesh;
    }
}
