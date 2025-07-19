#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using PlantPlanet._Editor;
using Unity.VisualScripting.YamlDotNet.Core.Tokens;
using Cysharp.Threading.Tasks;
namespace PlantPlanet._Editor
{
    /// <summary>
    /// Json匯出
    /// </summary>
    [CustomEditor(typeof(JsonConvertFormData))]
    
    public class JsonConvertFormDataEditor : Editor
    {

        public JsonConvertFormData tar;

        public string fileName = "";

        public void OnEnable()
        {
            tar = target as JsonConvertFormData;
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            if (GUILayout.Button("匯出"))
            {
                tar.Export().Forget();
                // tar.TestA();
            }
            if (GUILayout.Button("匯入"))
            {
              //  tar.ImportJsonToClass<AndroidArchitecture>(fileName, res => { }).Forget();
                // tar.TestA();
            }
        }






    }//----class JsonConvertFormDataEditor

}
#endif