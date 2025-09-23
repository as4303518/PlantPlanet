#if UNITY_EDITOR
using Common.Support;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UI;
using UnityEngine;

namespace Common._Editor
{
    [CustomEditor(typeof(CustomButton))]
    public class CustomButtonEditor : ButtonEditor
    {
        private CustomButton tar;
        private SerializedProperty againClickTimeProp;


        private new  void OnEnable()
        {
            base.OnEnable();
            tar = (CustomButton)target;
            againClickTimeProp = serializedObject.FindProperty("againClickTime");

        }
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
             EditorGUILayout.PropertyField(againClickTimeProp);
            serializedObject.ApplyModifiedProperties();


        }
    }
}
#endif
