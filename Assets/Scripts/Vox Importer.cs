using UnityEditor.AssetImporters;
using UnityEngine;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UIElements;

/*
 * Unity Custom Importer Documentation:
 * https://docs.unity3d.com/6000.1/Documentation/Manual/ScriptedImporters.html
 */

//// IMPORTING

[ScriptedImporter(1, "vox")] // Looks for vox file-type
public class VoxImporter : ScriptedImporter
{
    public override void OnImportAsset(AssetImportContext ctx)
    {
        File.ReadAllBytes(ctx.assetPath);
    }
}

//// INSPECTOR

[CustomEditor(typeof(VoxImporter))]
public class CubeImporterEditor : ScriptedImporterEditor
{
    public override void OnInspectorGUI()
    {
        //var colorShift = new GUIContent("Color Shift");
        //var prop = serializedObject.FindProperty("m_ColorShift");
        //EditorGUILayout.PropertyField(prop, colorShift);
        base.ApplyRevertGUI();
    }
}