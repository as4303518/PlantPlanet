using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json;
using PlantPlanet.Game;
using System.Linq;


//[ExecuteInEditMode]
public class Test : MonoBehaviour
{
    // [Serializable]


    public static class aData
    {
        public static string name = "不知道2";
        public static ArchitectureKind architecture= ArchitectureKind.TreePlantFarm;
        

    }

    public Dictionary<uint ,string >dict= new Dictionary<uint, string>() 
    {
         { 1,"g"},
         { 2,"t"},
         { 3,"w"},
         { 5,"a"},
    };   


    public void TestA()
    {
        string text = "{\"1\":\"s\",\"2\":\"d\",\"4\":\"f\",\"5\":\"kljkl\"}";
        dict=JsonConvert.DeserializeObject<Dictionary<uint ,string>>(text);
        //Debug.Log("可轉化嗎?=>" + mData.dict.Count);
        Debug.Log("可轉化嗎?=>"+JsonConvert.SerializeObject(dict)) ;

    }
  

    void OnGUI()
    {
        GUI.Box(new Rect(10, 10, 100, 90), "看?里！");
        var e = Event.current;

        switch (e.type)
        {

            case EventType.MouseDown:
                Debug.Log("點擊滑鼠了");
                break;
        }
    }
}



[CustomEditor(typeof(Test))]
public class TestEditor : Editor 
{

    private Test tar;

    

    private void OnEnable()
    {
        tar = (Test)target;
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        if (GUILayout.Button("開始"))
        {
            tar.TestA();
        }

    }








}
