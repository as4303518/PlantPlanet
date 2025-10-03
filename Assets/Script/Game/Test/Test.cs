using Common.Support;
using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;



//[ExecuteInEditMode]
public class Test : MonoBehaviour
{

    [SerializeField]
    private MaskableGraphic graphic;



    private CancellationTokenSource tokenSource = null;

    public async UniTask TestA()
    {
        tokenSource?.Cancel();
        tokenSource = new CancellationTokenSource();
        await graphic.tMaskHardHighLight(token: tokenSource);

       /* if (spriteRenderer != null)
        {
            float width = spriteRenderer.sprite.rect.width / spriteRenderer.sprite.pixelsPerUnit;
            float height = spriteRenderer.sprite.rect.height / spriteRenderer.sprite.pixelsPerUnit;
            Debug.Log("bonder=>" + spriteRenderer.bounds);
            Debug.Log("bonder w=>" +width+"bonder h=>"+height);
            Debug.Log("rect size=>" + spriteRenderer.sprite.rect.size+ "bonder size=>" + spriteRenderer.sprite.bounds.size);
        }*/

        /*    seq.Append(coinIcon.DOScale(1.5f, 0.2f).SetEase(Ease.OutBack)) // 爆發放大
               .Append(coinIcon.DOShakeScale(0.3f, 0.3f, 20, 90, true))    // 碎抖動                            // 淡出
               .OnComplete(() =>
               {
                   coinIcon.transform.localScale = Vector3.one;
               });*/

        


    }




    private async UniTask CountDown() 
    {
        uint num = 0;
        while (true) 
        {
           // if (gameObject == null) return;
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
