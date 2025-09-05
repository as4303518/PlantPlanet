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
using Newtonsoft.Json;
using System.Linq;
using TMPro;
using System.Runtime.CompilerServices;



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

    public RectTransform arrowHole;
    private CancellationTokenSource LevelArrowTweenToken = null;


    public GameObject tarObj = null;
    public void TestA()
    {
        LevelArrowTween();

        //  ints.Remove(mlevel);
        //Debug.Log("狀態=>"+arrA.SequenceEqual(arrb));
        //   var data = ArchitectureFixedData.GetArchitectureProduceList(ArchitectureKind.Sawmill, mlevel);

        //Debug.Log("等級是"+mlevel+"測試=>"+JsonConvert.SerializeObject(data));
        // transform.DOMoveX(1, 1).ToUniTask().AttachExternalCancellation();
    }


    /// <summary>
    /// 等級綠色箭頭的特效tween
    /// </summary>
    private void LevelArrowTween()
    {
        Zero();
        Debug.Log("設定動畫");
        arrowHole.anchoredPosition = new Vector2(-250, arrowHole.anchoredPosition.y);

        arrowHole.DOAnchorPosX(250, 1).SetLoops(-1, LoopType.Restart).WithCancellation(LevelArrowTweenToken.Token).Forget();


        //WithCancellation
    }

    public void Zero() 
    {
        Debug.Log("歸零");
        LevelArrowTweenToken?.Cancel();
        LevelArrowTweenToken = new CancellationTokenSource();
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
        if (GUILayout.Button("TestA"))
        {
            tar.TestA();
        }
        if (GUILayout.Button("歸零"))
        {
           // tar.ExeAni().Forget();
           tar.Zero();
        }

        serializedObject.ApplyModifiedProperties();


    }








}
