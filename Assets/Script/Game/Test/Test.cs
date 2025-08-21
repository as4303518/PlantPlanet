using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEditor;
using UnityEngine;
using PlantPlanet.Game;
using Common.Support;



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
    }
    public CancellationTokenSource token=new CancellationTokenSource();
    public Transform tar;

    public void TestA()
    {
        token.Cancel();
        tt?.Kill();
        Debug.Log("執行a");
    }
    Tween tt;
    public async UniTask ExeAni()
    {
        token = new CancellationTokenSource();
         await tar.DOScale(new Vector3(3,3,3),5).SetEase( Ease.InOutElastic).WithCancellation(token.Token); ;
         await tar.DOMoveX(tar.position.x+10, 5).SetEase(Ease.InOutElastic);
        Debug.Log("執行exeAni");
    }

    public void TestB()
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
        if (GUILayout.Button("執行"))
        {
            tar.ExeAni().Forget();
        }

    }








}
