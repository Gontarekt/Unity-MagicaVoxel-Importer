using System;
using UnityEditor;
using UnityEngine;

public class VoxelHandler : MonoBehaviour
{
    public Voxel[] voxels;

    void Awake()
    {
        
    }
    void Start()
    {
        
    }

    void Update()
    {
        //if (voxels != null) { Debug.Log("Voxel Count: " + voxels.Length); } else { Debug.Log("No Voxels on VoxelHandler script!"); } 

        Debug.Log("FramesPerSecond: " + 1.0f / Time.deltaTime);
    }
}
