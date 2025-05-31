using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Rendering;
using UnityEngine;
using static VoxelHandler;

/*
 * Serialization Documentation:
 * https://docs.unity3d.com/6000.1/Documentation/Manual/script-serialization-custom-serialization.html
 */

public class VoxelHandler : MonoBehaviour, ISerializationCallbackReceiver
{
    public Dictionary<Vector3Int, Voxel> voxels;
    public SerializableVoxels serializableVoxels;
    public int sizeX, sizeY, sizeZ;
    private MeshFilter meshFilter;

    //// DEBUG
    float debugTime = 0.0f;
    bool meshRecalculated = false;
    //// DEBUG

    [Serializable]
    public struct SerializableVoxels
    {
        public Vector3Int[] positionKeys;
        public Voxel[] voxelElements;
    }

    /// SERIALIZATION

    public void OnBeforeSerialize()
    {
        serializableVoxels = new SerializableVoxels();
        if (voxels == null) { voxels = new Dictionary<Vector3Int, Voxel>(); }

        var totalVoxels = voxels.Count;
        serializableVoxels.positionKeys  = new Vector3Int[totalVoxels];
        serializableVoxels.voxelElements = new Voxel[totalVoxels];
        int iterator = 0;
        foreach (var (position,voxel) in voxels)
        {
            serializableVoxels.positionKeys[iterator]  = position;
            serializableVoxels.voxelElements[iterator] = voxel;
            iterator++;
        }
    }

    // Notably the Inspector calls this after any modification to the Serialized field (serializableVoxels). This as a result updates the voxels dictionary.
    public void OnAfterDeserialize()
    {
        voxels = new Dictionary<Vector3Int, Voxel>();
        if (serializableVoxels.voxelElements.Length > 0)
        {
            for (int i = 0; i <  serializableVoxels.voxelElements.Length; i++)
            {
                var voxel    = serializableVoxels.voxelElements[i];
                var position = serializableVoxels.positionKeys[i];
                voxels.Add(position, voxel);
            }
        }

        // Clear serialized field from memory.
        serializableVoxels.positionKeys  = null;
        serializableVoxels.voxelElements = null;
    }

    /// MONOBEHAVIOUR

    void Awake()
    {
        
    }
    void Start()
    {
        meshFilter = gameObject.GetComponent<MeshFilter>();
    }

    void Update()
    {
        //// DEBUG
        //if (voxels != null) 
        //{ 
        //    Debug.Log("Voxel Count: " + voxels.Count);
        //    if (voxels.Count > 0)
        //    {
        //        // Just print first voxel for debugging purposes (testing serialization & inspector modifications for example).
        //        foreach (var (position, voxel) in voxels)
        //        {
        //            Debug.Log("Voxel Health: " + voxel.health);
        //            break;
        //        }
        //    }
        //}
        //else { Debug.Log("No Voxels on VoxelHandler script!"); } 
        Debug.Log("FramesPerSecond: " + 1.0f / Time.deltaTime);

        /// Test Removing one half of the model
        //debugTime += Time.deltaTime;    
        //if (debugTime > 10.0f && meshRecalculated == false)
        //{
        //    /// Test removing voxels
        //    int minX = voxels.Keys.Min(pos => pos.x);
        //    int maxX = voxels.Keys.Max(pos => pos.x);
        //    int midX = minX + (maxX - minX + 1) / 2;

        //    var keysToRemove = voxels.Keys
        //        .Where(pos => pos.x < midX)
        //        .ToList();

        //    foreach (var key in keysToRemove)
        //    {
        //        voxels.Remove(key);
        //    }
        //    /// 
         
        //    meshFilter.mesh = VoxelHelper.CalculateGreedyVoxelMesh(voxels);

        //    meshRecalculated = true;

        //    Debug.Log("Mesh Recalculating!");
        //}

        /// Test removing random voxels frequently.
        const int numVoxelsToRemove = 100;
        const float tickDuration    = 0.25f;
        debugTime += Time.deltaTime;
        if (debugTime > tickDuration)
        {
            var keys        = voxels.Keys.ToList();
            int removeCount = Mathf.Min(numVoxelsToRemove, keys.Count);
            var rand        = new System.Random();

            for (int i = 0; i < removeCount; i++)
            {
                int index = rand.Next(keys.Count);
                var keyToRemove = keys[index];
                voxels.Remove(keyToRemove);
                keys.RemoveAt(index);
            }

            meshFilter.mesh = VoxelHelper.CalculateGreedyVoxelMesh(voxels);
            debugTime       = 0.0f; // Reset Timer
            Debug.Log("Mesh Recalculating!");
        }
        //// DEBUG       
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
