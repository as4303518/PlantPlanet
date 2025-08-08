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

    public struct Asd
    {
        public List<string> strList;
        public int [] numList;
        public bool boolPro;
        public string str;

    }

    public Asd asd = new Asd();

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
         { 5,"a"}
    };

    public TestName testName;

    public void Awake()
    {
        Invoke(testName.ToString(), 1f);
    }


    public void TestA()
    {
        Debug.Log("執行a");
    }

    public void TestC()
    {
        Debug.Log("執行c");
    }

    public enum TestName
    {
        TestA,
        TestB,
        TestC

    }

    public void OnDestroy()
    {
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
