using System;
using UnityEditor;
using UnityEditor.Rendering;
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

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(transform.position, 0.1f);
        Gizmos.DrawLine(transform.position, transform.position + transform.forward);
    }
}
