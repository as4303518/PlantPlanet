#if UNITY_EDITOR
using Cysharp.Threading.Tasks;
using PlantPlanet.Game;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace PlantPlanet._Editor
{
    [CustomEditor(typeof(Move))]
    public class MoveEditor : Editor
    {
        private Move tar;

        private SerializedProperty targetAngleProp;
        private SerializedProperty speedProp;
        private SerializedProperty underPieceProp;
        private SerializedProperty moveTypeProp;

        private void OnEnable()
        {
            tar = (Move)target;
            targetAngleProp = serializedObject.FindProperty("targetAngle");
            speedProp = serializedObject.FindProperty("speed");
            underPieceProp = serializedObject.FindProperty("underPiece");
            moveTypeProp = serializedObject.FindProperty("moveType");
        }

        public override  void OnInspectorGUI()
        {
            //base.OnInspectorGUI();

            EditorGUI.BeginDisabledGroup(true);
            EditorGUILayout.ObjectField("Script", MonoScript.FromMonoBehaviour(tar), typeof(Move), false);
            EditorGUI.EndDisabledGroup();

            EditorGUILayout.PropertyField(targetAngleProp);
            EditorGUILayout.PropertyField(speedProp);
            EditorGUILayout.PropertyField(moveTypeProp);
            EditorGUILayout.PropertyField(underPieceProp);


           /* if (GUILayout.Button("走往目標"))
            {
                //tar.StartCoroutine(tar.NormalMoveToTargetAngle(tar.TargetAngle));
                //tar.StartCoroutine(tar.ReverseMoveToTargetAngle(tar.TargetAngle));
                tar.StartCoroutine(tar.MoveChara(tar.TargetAngle, direction =>
                {
                    Debug.Log("走路的方向=>" + direction);
                }));
            }*/
            if (GUILayout.Button("走往目標"))
            {
                //tar.StartCoroutine(tar.NormalMoveToTargetAngle(tar.TargetAngle));
                //tar.StartCoroutine(tar.ReverseMoveToTargetAngle(tar.TargetAngle));
                tar.MoveChara(tar.TargetAngle, direction =>
                {
                    Debug.Log("走路的方向=>" + direction);
                }).Forget();
            }

            serializedObject.ApplyModifiedProperties();
        }

    }
}

#endif
