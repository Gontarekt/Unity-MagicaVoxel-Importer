using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.AssetImporters;
using UnityEngine;
using System.IO;
using UnityEngine.UIElements;
using UnityEngine.Android;
using System.Collections.Generic;

/*
 * Unity Custom Importer Documentation:
 * https://docs.unity3d.com/6000.1/Documentation/Manual/ScriptedImporters.html
 * 
 * MagicaVoxel vox file format Documentation:
 * https://github.com/ephtracy/voxel-model/blob/master/MagicaVoxel-file-format-vox.txt
 * 
 * Unity Mesh Documentation:
 * https://docs.unity3d.com/6000.1/Documentation/ScriptReference/Mesh.html
 * 
 * In order for variables to show on Inspector to be edited, you must declare it as a SerializeField AND add to the OnInspectorGui() Function!
 * If you want data to persist, e.g. values set to a Monobehaviour Script, you must add SerializeField to the variables.
 * After making edits to the importer, right click on the asset and click 'Reimport' and it should update.
 */

//// IMPORTING

[ScriptedImporter(1, "vox")] // Looks for vox file-type
public class VoxImporter : ScriptedImporter
{
    [SerializeField] private bool addVoxelDataScript        = true; // Store the voxels as a component on asset
    [SerializeField] private bool useGreedyMeshingAlgorithm = true; 
    [SerializeField] private bool use1DArrays               = true; 
    [SerializeField] private float[] emissionPower    = new float[256]; // Emission power 0 to 1 for each colour index.
    [SerializeField] private Vector2[] metallicLevels = new Vector2[256]; // Metalic Power 0 to 1 and Smoothness Value -0.5f to 0.5f (This is because default smoothness is 0.5. I can keep the initialised inspector values this way).

    public override void OnImportAsset(AssetImportContext ctx)
    {
        //// PREP VARIABLES
        
        Dictionary<Vector3Int, Voxel> voxels = new Dictionary<Vector3Int, Voxel>();
        uint[] colourPallete = new uint[256];
        Vector3Int modelSize = new Vector3Int();
        Voxel[] voxelsArray  = new Voxel[] { };

        //// START FILE STREAM

        FileStream fileStream     = File.Open(ctx.assetPath, FileMode.Open);
        BinaryReader binaryReader = new BinaryReader(fileStream);

        //// FILE STRUCTURE / HEADER

        char[] id      = binaryReader.ReadChars(4);
        int versionNum = binaryReader.ReadInt32();

        //// CHUNK STRUCTURE
        // id of 'MAIN' should be initial chunk, and parent of all other chunks, the importer should read children chunk recursively.

        bool customPalleteExists = false;

        // Keep reading whilst there are more bytes to read.
        // vox files only store chunks at this point, so I know there should at least be the base chunk variables to read, which may have an Id determining if
        // there is more to read.
        while (fileStream.Position < binaryReader.BaseStream.Length)
        {
            char[] chunkID                = binaryReader.ReadChars(4);
            int numBytesOfChunkContent    = binaryReader.ReadInt32();
            int numBytesOfChildrenContent = binaryReader.ReadInt32();

            string chunkIDString = new string(chunkID);
            Debug.Log("chunkIDString: " + chunkIDString);
            switch (chunkIDString)
            {
                case "MAIN":
                    break;
                case "SIZE":
                    // X, Y, Z 
                    // Note MagicaVoxel's vertical axis is z instead of y.
                    modelSize.x = binaryReader.ReadInt32();
                    modelSize.z = binaryReader.ReadInt32();
                    modelSize.y = binaryReader.ReadInt32();

                    break;
                case "XYZI":
                    int numVoxels = binaryReader.ReadInt32();

                    voxelsArray = new Voxel[modelSize.x * modelSize.y * modelSize.z];

                    Debug.Log("VoxelArray Size: " + voxelsArray.Length);

                    for (int voxelNum = 0; voxelNum < numVoxels; voxelNum++)
                    {
                        int x = binaryReader.ReadByte();
                        int y = binaryReader.ReadByte();
                        int z = binaryReader.ReadByte();
                        byte colorIndex = binaryReader.ReadByte(); // Position in RGBA Colour Pallete

                        // MagicaVoxel uses Z direction for up and down (Gravity direction), swap y and z to match Unity's coordinate system.
                        // Also to get the model to face forwards, we need to invert the z axis

                        var voxel           = new Voxel();      
                        voxel.colourIndex   = colorIndex;
                        Vector3Int position = new Vector3Int(x, z, modelSize.z - 1 - y);
                        voxels.Add(position, voxel);

                        voxelsArray[VoxelHelper.ConvertPositionToArrayIndex(position, modelSize)] = voxel;
                    }

                    break;
                case "RGBA": // This is how the colour index gets the correct colour (index based on position in pallete).
                    customPalleteExists = true;

                    // NOTE: color [0-254] are mapped to palette index [1-255]
                    for (int i = 0; i < 256; i++)
                    {
                        byte red   = binaryReader.ReadByte();
                        byte green = binaryReader.ReadByte();
                        byte blue  = binaryReader.ReadByte();
                        byte alpha = binaryReader.ReadByte();

                        colourPallete[i] = (uint)((alpha << 24) | (red << 16) | (green << 8) | blue);
                    }

                    break;
                default: // UNKNOWN CHUNK
                    Debug.Log("Unknown MagicaVoxel Chunk!");
                    break;
            }
        }

        if (!customPalleteExists)
        {
            /// MagicaVoxel Default Pallete
            colourPallete = new uint[]{
                0x00000000, 0xffffffff, 0xffccffff, 0xff99ffff, 0xff66ffff, 0xff33ffff, 0xff00ffff, 0xffffccff, 0xffccccff, 0xff99ccff, 0xff66ccff, 0xff33ccff, 0xff00ccff, 0xffff99ff, 0xffcc99ff, 0xff9999ff,
                0xff6699ff, 0xff3399ff, 0xff0099ff, 0xffff66ff, 0xffcc66ff, 0xff9966ff, 0xff6666ff, 0xff3366ff, 0xff0066ff, 0xffff33ff, 0xffcc33ff, 0xff9933ff, 0xff6633ff, 0xff3333ff, 0xff0033ff, 0xffff00ff,
                0xffcc00ff, 0xff9900ff, 0xff6600ff, 0xff3300ff, 0xff0000ff, 0xffffffcc, 0xffccffcc, 0xff99ffcc, 0xff66ffcc, 0xff33ffcc, 0xff00ffcc, 0xffffcccc, 0xffcccccc, 0xff99cccc, 0xff66cccc, 0xff33cccc,
                0xff00cccc, 0xffff99cc, 0xffcc99cc, 0xff9999cc, 0xff6699cc, 0xff3399cc, 0xff0099cc, 0xffff66cc, 0xffcc66cc, 0xff9966cc, 0xff6666cc, 0xff3366cc, 0xff0066cc, 0xffff33cc, 0xffcc33cc, 0xff9933cc,
                0xff6633cc, 0xff3333cc, 0xff0033cc, 0xffff00cc, 0xffcc00cc, 0xff9900cc, 0xff6600cc, 0xff3300cc, 0xff0000cc, 0xffffff99, 0xffccff99, 0xff99ff99, 0xff66ff99, 0xff33ff99, 0xff00ff99, 0xffffcc99,
                0xffcccc99, 0xff99cc99, 0xff66cc99, 0xff33cc99, 0xff00cc99, 0xffff9999, 0xffcc9999, 0xff999999, 0xff669999, 0xff339999, 0xff009999, 0xffff6699, 0xffcc6699, 0xff996699, 0xff666699, 0xff336699,
                0xff006699, 0xffff3399, 0xffcc3399, 0xff993399, 0xff663399, 0xff333399, 0xff003399, 0xffff0099, 0xffcc0099, 0xff990099, 0xff660099, 0xff330099, 0xff000099, 0xffffff66, 0xffccff66, 0xff99ff66,
                0xff66ff66, 0xff33ff66, 0xff00ff66, 0xffffcc66, 0xffcccc66, 0xff99cc66, 0xff66cc66, 0xff33cc66, 0xff00cc66, 0xffff9966, 0xffcc9966, 0xff999966, 0xff669966, 0xff339966, 0xff009966, 0xffff6666,
                0xffcc6666, 0xff996666, 0xff666666, 0xff336666, 0xff006666, 0xffff3366, 0xffcc3366, 0xff993366, 0xff663366, 0xff333366, 0xff003366, 0xffff0066, 0xffcc0066, 0xff990066, 0xff660066, 0xff330066,
                0xff000066, 0xffffff33, 0xffccff33, 0xff99ff33, 0xff66ff33, 0xff33ff33, 0xff00ff33, 0xffffcc33, 0xffcccc33, 0xff99cc33, 0xff66cc33, 0xff33cc33, 0xff00cc33, 0xffff9933, 0xffcc9933, 0xff999933,
                0xff669933, 0xff339933, 0xff009933, 0xffff6633, 0xffcc6633, 0xff996633, 0xff666633, 0xff336633, 0xff006633, 0xffff3333, 0xffcc3333, 0xff993333, 0xff663333, 0xff333333, 0xff003333, 0xffff0033,
                0xffcc0033, 0xff990033, 0xff660033, 0xff330033, 0xff000033, 0xffffff00, 0xffccff00, 0xff99ff00, 0xff66ff00, 0xff33ff00, 0xff00ff00, 0xffffcc00, 0xffcccc00, 0xff99cc00, 0xff66cc00, 0xff33cc00,
                0xff00cc00, 0xffff9900, 0xffcc9900, 0xff999900, 0xff669900, 0xff339900, 0xff009900, 0xffff6600, 0xffcc6600, 0xff996600, 0xff666600, 0xff336600, 0xff006600, 0xffff3300, 0xffcc3300, 0xff993300,
                0xff663300, 0xff333300, 0xff003300, 0xffff0000, 0xffcc0000, 0xff990000, 0xff660000, 0xff330000, 0xff0000ee, 0xff0000dd, 0xff0000bb, 0xff0000aa, 0xff000088, 0xff000077, 0xff000055, 0xff000044,
                0xff000022, 0xff000011, 0xff00ee00, 0xff00dd00, 0xff00bb00, 0xff00aa00, 0xff008800, 0xff007700, 0xff005500, 0xff004400, 0xff002200, 0xff001100, 0xffee0000, 0xffdd0000, 0xffbb0000, 0xffaa0000,
                0xff880000, 0xff770000, 0xff550000, 0xff440000, 0xff220000, 0xff110000, 0xffeeeeee, 0xffdddddd, 0xffbbbbbb, 0xffaaaaaa, 0xff888888, 0xff777777, 0xff555555, 0xff444444, 0xff222222, 0xff111111
            };
        }

        //// CREATE OBJECT FROM DESERIALIZED PROPERTIES

        Debug.Log("VoxelNum: " + voxels.Count);

        var gameObject = new GameObject();   

        /// TEXTURE
        
        var texture = new Texture2D(256, 1, TextureFormat.ARGB32, false);
        texture.filterMode = FilterMode.Point;

        var emissionTexture = new Texture2D(256, 1, TextureFormat.ARGB32, false);       
        emissionTexture.filterMode = FilterMode.Point;

        var metallicTexture = new Texture2D(256, 1, TextureFormat.ARGB32, false);
        metallicTexture.filterMode = FilterMode.Point;

        // https://docs.unity3d.com/Manual/StandardShaderMaterialParameterMetallic.html
        // Metallic levels controlled by Red Channel, Smoothness by Alpha Channel.

        for (int pixel = 0; pixel < colourPallete.Length; pixel++)
        {
            uint unprocessedColour = colourPallete[pixel];
            byte a = (byte)((unprocessedColour >> 24) & 0xFF);
            byte r = (byte)((unprocessedColour >> 16) & 0xFF);
            byte g = (byte)((unprocessedColour >> 8) & 0xFF);
            byte b = (byte)((unprocessedColour) & 0xFF);

            Color32 colour = new Color32(r,g,b,a);
            texture.SetPixel(pixel, 0, colour);

            // Emission Colour will be the same as the voxel colour, but factored by emission power
            Color emissionColour = new Color((r / 255.0f) * emissionPower[pixel], (g / 255.0f) * emissionPower[pixel], (b / 255.0f) * emissionPower[pixel]);
            emissionTexture.SetPixel(pixel, 0, emissionColour);

            // Red channel controls Metallic power, Alpha Channel Controls Smoothness.
            Color metallicColour = new Color(metallicLevels[pixel].x, 0, 0, 0.5f + metallicLevels[pixel].y);
            metallicTexture.SetPixel(pixel, 0, metallicColour);
        }

        texture.Apply();
        texture.name = "Main Texture";
        ctx.AddObjectToAsset("Texture", texture);

        emissionTexture.Apply();
        emissionTexture.name = "EmissionMask";
        ctx.AddObjectToAsset("EmissionMap", emissionTexture);

        metallicTexture.Apply();
        metallicTexture.name = "MetallicMask";
        ctx.AddObjectToAsset("MetallicMap", metallicTexture);

        /// MESH

        Mesh voxelMesh;
        if (!use1DArrays) { voxelMesh = useGreedyMeshingAlgorithm ? VoxelHelper.CalculateGreedyVoxelMesh(voxels) : VoxelHelper.CalculateSimpleVoxelMesh(voxels); }
        else { voxelMesh = VoxelHelper.CalculateSimpleVoxelMesh(voxelsArray, modelSize); }
        ctx.AddObjectToAsset("Mesh", voxelMesh);

        if (voxelMesh != null)
        {
            Debug.Log("VoxelMesh Vertices: " + voxelMesh.vertices.Length + " Indices: " + voxelMesh.triangles.Length); //// DEBUG
          
            var meshFilter   = gameObject.AddComponent<MeshFilter>();
            meshFilter.mesh  = voxelMesh;
            var meshRenderer = gameObject.AddComponent<MeshRenderer>();

            /// MATERIAL
             
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            //var material = new Material(Shader.Find("Custom/VoxelShader"));
            if (material != null)
            {                
                /// EMISSION
                material.SetTexture("_EmissionMap", emissionTexture);
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                material.SetColor("_EmissionColor", Color.white);

                /// METALLIC
                material.SetTexture("_MetallicGlossMap", metallicTexture);
                material.SetFloat("_Smoothness", 1f);
                material.SetFloat("_Metallic", 1f);
                material.EnableKeyword("_METALLICGLOSSMAP");

                /// BASE MAP
                material.mainTexture = texture;
                material.name = "VoxelMaterial";
                material.color = Color.gray;
                meshRenderer.sharedMaterial = material;
                ctx.AddObjectToAsset("Material", material); 
            }
            else { Debug.Log("Material is Null!"); }
        }

        if (addVoxelDataScript)
        {
            var voxelData    = gameObject.AddComponent<VoxelHandler>();
            voxelData.voxels = voxels;
            voxelData.size   = modelSize;
        }

        ctx.AddObjectToAsset("VoxelObject", gameObject);
        ctx.SetMainObject(gameObject);

        //// CLOSE FILE / END

        binaryReader.Close();
        fileStream.Close();
    }
}

//// INSPECTOR

[CustomEditor(typeof(VoxImporter))]
public class CubeImporterEditor : ScriptedImporterEditor
{
    public override void OnInspectorGUI()
    {
        base.ApplyRevertGUI();

        //// SCRIPT

        EditorGUILayout.Space();
        var name1 = new GUIContent("Add Voxel Data Script");
        var prop = serializedObject.FindProperty("addVoxelDataScript");
        EditorGUILayout.PropertyField(prop, name1);

        EditorGUILayout.Space();
        var name3 = new GUIContent("Use 1D Arrays to Store Voxels");
        var prop3 = serializedObject.FindProperty("use1DArrays");
        EditorGUILayout.PropertyField(prop3, name3);

        EditorGUILayout.Space();
        var name2 = new GUIContent("Use Greedy Meshing Algorithm");
        var prop2 = serializedObject.FindProperty("useGreedyMeshingAlgorithm");
        EditorGUI.BeginDisabledGroup(prop3.boolValue); // Currently don't have greedy meshing for 1D array
        EditorGUILayout.PropertyField(prop2, name2);
        EditorGUI.EndDisabledGroup();

        //// MATERIAL

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Material", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        /// EMISSION
        var emissionPowerDropdown = new GUIContent("ColourIndex Emission Powers");
        var emissionDropdown = serializedObject.FindProperty("emissionPower");
        EditorGUILayout.PropertyField(emissionDropdown, emissionPowerDropdown);

        /// METALLIC
        EditorGUILayout.Space();
        EditorGUILayout.HelpBox("X: Metallic 0 to 1 \nY: Smoothness 0 to 1, 0 being 0.5 (Default Level) & -0.5f being smoothness of 0", MessageType.Info);
        var metallicLevelsDropdown = new GUIContent("ColourIndex Metallic & Smoothness Levels");
        var metallicDropdown = serializedObject.FindProperty("metallicLevels");
        EditorGUILayout.PropertyField(metallicDropdown, metallicLevelsDropdown);      
    }
}