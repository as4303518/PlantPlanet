using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;


//[ExecuteInEditMode]
public class Test : MonoBehaviour
{
    // Start is called before the first frame update

    [SerializeField]private Transform[] trans;

    public float self, tar;
    public float result;



    public async void Start()
    {
        var cts = new CancellationTokenSource();
        WaitComplete(cts.Token).Forget();
    }

    private async UniTask  WaitComplete(CancellationToken token)
    {
        bool aa=false;
        int num = 0;
        while (num<10)
        {
            // await UniTask.Yield();
            await UniTask.WaitUntil(()=>aa);
            await UniTask.Delay(1000, cancellationToken: token);
            num++;
        }


    }


    public void Update()
    {
        result=Mathf.DeltaAngle(self, tar);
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
