using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;


//[ExecuteInEditMode]
public class Test : MonoBehaviour
{
    // Start is called before the first frame update

    [SerializeField]private Transform[] trans;

    public float self, tar;
    public float result;
    [SerializeField]
    private int num = 0;
    private CancellationTokenSource cts=null;

    [SerializeField]
    private ScrollRect scrollRect;

    public  void Start()
    {
        StartAsync();
    }

    public  void StartAsync()
    {
        /*num = 0;
        cts = new CancellationTokenSource();
        WaitComplete(cts.Token).Forget();*/
        ScrollRectValue().Forget();
    } 

    private async UniTask ScrollRectValue()
    {
        
        while (true)
        {
            Debug.Log("當前值=>"+ scrollRect.normalizedPosition);
            await UniTask.Delay(100);
        }

    }

    private async UniTask  WaitComplete(CancellationToken token)
    {
        while (true)
        {
            num++;
            await UniTask.Delay(100);
            await UniTask.Yield(token);
        }
    }

    public void InitCts()
    {
        cts.Cancel();
        cts.Dispose();
        cts = null;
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
            tar.StartAsync();
        }
        if (GUILayout.Button("停止"))
        {
            tar.InitCts();
        }

    }








}
