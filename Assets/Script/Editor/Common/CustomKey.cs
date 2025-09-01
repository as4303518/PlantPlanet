#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;
using PlantPlanet.Support;
using Cysharp.Threading.Tasks;
using Common.Support;


namespace Common._Editor
{
    public class CustomKey : Editor
    {
        [MenuItem("Custom快捷鍵/F1按鍵 _F1")]
        public static void EditorPause()
        {
            Debug.Log("####繼續!");
            EditorApplication.isPlaying = !EditorApplication.isPlaying;


        }
        [MenuItem("Custom快捷鍵/F2按鍵 _F2")]
        public static void EditorPlay()
        {
            Debug.Log("####暫停!");
            EditorApplication.isPaused = !EditorApplication.isPaused;

        }
        [MenuItem("Custom快捷鍵/F3按鍵 _F3")]
        public static void NextPlay()
        {
            Debug.Log("####下一偵!");

            EditorApplication.Step();

        }
    }

    public class CustomButtonMenu
    {
        private static readonly string FontPath = "Assets/Application/Fonts/SDF/BlackShadow.asset"; 

        [MenuItem("GameObject/UI/Custom Button", false, 2000)]
        static void CreateCustomButton(MenuCommand menuCommand)
        {
            GameObject go = new GameObject("CustomButton", typeof(RectTransform),typeof(Image),typeof(CustomButton));
            TextMeshProUGUI text = new GameObject("Text", typeof(RectTransform),typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
            text.text = "new";
            text.fontStyle = FontStyles.Bold;
            text.alignment = TextAlignmentOptions.Center;
            text.GetComponent<RectTransform>().SetExtensionsBoundary(go.transform);
            LoadAssetManager.LoadAsset<TMP_FontAsset>(FontPath, res => { text.font = res; }).Forget();

            GameObjectUtility.SetParentAndAlign(go, menuCommand.context as GameObject);
            //這行會把你新建的物件 (go) 放到選取的物件底下，並且自動對齊 RectTransform

            Undo.RegisterCreatedObjectUndo(go, "Create " + go.name);
            //Undo 系統 知道這個物件是剛剛建立 樣使用者就可以按 Ctrl+Z 或 ⌘+Z 把這個物件刪掉

            Selection.activeObject = go;
            //生成的物件設成 當前選取的物件
        }
    }


}
#endif
