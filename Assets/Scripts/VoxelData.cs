using UnityEngine;

[CreateAssetMenu(fileName = "VoxelData", menuName = "Scriptable Objects/VoxelData")]
public class VoxelData : ScriptableObject
{
    public Voxel[] voxels;
}