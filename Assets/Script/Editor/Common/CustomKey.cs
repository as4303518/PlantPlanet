#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;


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
}
#endif
