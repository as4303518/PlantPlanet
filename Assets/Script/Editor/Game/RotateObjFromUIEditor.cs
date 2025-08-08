#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Common._Editor
{
    [CustomEditor(typeof(RotateObjFromUI))]
    public class RotateObjFromUIEditor : Editor
    {
        private RotateObjFromUI tar = null;
        private SerializedProperty specifyAngleProp;


        private void OnEnable()
        {
            tar = (RotateObjFromUI)target;
            specifyAngleProp = serializedObject.FindProperty("specifyAngle");
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            // EditorGUILayout.FloatField(specifyAngle);
            /* if (GUILayout.Button("�}�l"))
             {
                 tar.FocusAngle(specifyAngleProp.floatValue).Forget();
             }*/


        }

    }
}
#endif