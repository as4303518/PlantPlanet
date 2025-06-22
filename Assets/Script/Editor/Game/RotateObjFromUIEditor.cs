using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.YamlDotNet.Core.Tokens;
using UnityEditor;
using UnityEngine;


[CustomEditor(typeof(RotateObjFromUI))]
public class RotateObjFromUIEditor : Editor
{
    private RotateObjFromUI tar = null;
    private SerializedProperty specifyAngleProp;


    private void OnEnable()
    {
        tar = (RotateObjFromUI)target;
        specifyAngleProp = serializedObject.FindProperty("specifyAngle");
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

       // EditorGUILayout.FloatField(specifyAngle);
       /* if (GUILayout.Button("¶}©l"))
        {
            tar.FocusAngle(specifyAngleProp.floatValue).Forget();
        }*/


    }











}
