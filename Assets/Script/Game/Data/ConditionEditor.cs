using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEditor;
using UnityEditorInternal;

namespace PlantPlanet.Game
{
    [Serializable]
    public class JudgeListAttribute : PropertyAttribute
    {
    }


    [CustomPropertyDrawer(typeof(JudgeListAttribute))]
    public class JudgeEnumEditor :PropertyDrawer
    {
        private ReorderableList list;

        
        public void OnEnable()
        {
            Debug.Log("有執行嗎?");
            list.drawElementCallback = DrawList;
            // tar = target as Condition;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            Debug.Log("執行");
            EditorGUI.BeginChangeCheck();
            var typeProp = property.FindPropertyRelative("conditionType");

            var thingProp = property.FindPropertyRelative("needThing");
            var serializedObject = typeProp.serializedObject;

            //根據type顯示相應的thing
            if (EditorGUI.EndChangeCheck())
            {
                foreach (var str in typeProp.enumDisplayNames)
                {

                    Debug.Log("測試=>" + str);
                }
                foreach (var str in typeProp.enumDisplayNames)
                {

                    Debug.Log("測試=>" + str);
                }

            }



            EditorGUILayout.PropertyField(property.FindPropertyRelative("count"));

            serializedObject.ApplyModifiedProperties();
            serializedObject.Update();
        }


        private void DrawList(Rect rect, int index, bool isActive, bool isFocused)
        {

        }


    }
}