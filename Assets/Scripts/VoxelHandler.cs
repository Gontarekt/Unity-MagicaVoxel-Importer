using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Rendering;
using UnityEngine;

public class VoxelHandler : MonoBehaviour
{
    [SerializeField] public Dictionary<Vector3Int, Voxel> voxels;

    void Awake()
    {
        
    }
    void Start()
    {
        
    }

    void Update()
    {
        if (voxels != null) { Debug.Log("Voxel Count: " + voxels.Count); } else { Debug.Log("No Voxels on VoxelHandler script!"); } 
        Debug.Log("FramesPerSecond: " + 1.0f / Time.deltaTime);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawSphere(transform.position, 0.1f);
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, transform.position + transform.forward);
        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, transform.position + transform.up);
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + transform.right);
    }
}
