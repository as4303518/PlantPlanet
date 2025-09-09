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

    private CancellationTokenSource LevelArrowTweenToken = null;


    public TextMeshProUGUI tarText= null;

    public Transform tar;

    public float waveValue = 1.0f;

    public float waveHeight, Speed;


    public async UniTask TestA()
    {
        LevelArrowTweenToken?.Cancel();
        //await UniTask.Yield();
        LevelArrowTweenToken = new CancellationTokenSource();
        await tarText.TextWaveCountEffect(1,Speed,waveHeight,LevelArrowTweenToken);

        //  tarText.TextWaveEffect(gameObject,4,20).Forget();
      /*  string name = "";
        await IngredientKind.Chicken.GetByProduction().eTranslate(str => name = str);

        Debug.Log("拿到的獎品=>"+name);*/
        //LevelArrowTween();
        //CountDown().Forget();

        //  ints.Remove(mlevel);
        //Debug.Log("狀態=>"+arrA.SequenceEqual(arrb));
        //   var data = ArchitectureFixedData.GetArchitectureProduceList(ArchitectureKind.Sawmill, mlevel);

        //Debug.Log("等級是"+mlevel+"測試=>"+JsonConvert.SerializeObject(data));
        // transform.DOMoveX(1, 1).ToUniTask().AttachExternalCancellation();
    }

    private async UniTask CountDown() 
    {
        uint num = 0;
        while (true) 
        {
           // if (gameObject == null) return;
            Debug.Log("記數=>"+num);
            await UniTask.WaitForSeconds(1);
            num++;
        }
    
    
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
            tar.TestA().Forget();
        }
        if (GUILayout.Button("歸零"))
        {
           // tar.ExeAni().Forget();
           tar.Zero();
        }

        serializedObject.ApplyModifiedProperties();


    }








}
