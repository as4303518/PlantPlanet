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
    public struct asd {

        public int index;
    
    }

    public List<string> asdArr;


    public void Awake()
    {
        Debug.Log("初始");
    }

    public void Start()
    {
        Debug.Log("開始");
    }

    public async UniTask TestA()
    {

        asd[] asdArr = new asd[2];

        for (int i = 0; i < asdArr.Length; i++) 
        {
        asdArr[i] = new asd() {  index=i};
        }
        Debug.Log("測試=>"+JsonConvert.SerializeObject(asdArr));


        await UniTask.Yield();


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
