using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.UIElements;

public class Move : MonoBehaviour
{
    // Start is called before the first frame update
    [Range(0,360)]
    [SerializeField] protected float targetAngle = 0;

    public float TargetAngle { get { return targetAngle; } set { targetAngle = value; } }

    [SerializeField] protected float speed=1;
    public MoveType moveType = MoveType.Idle;



    public IEnumerator MoveToTargetAngle(float _targetAngle)
    {
        Debug.Log("點擊移動");
        if (moveType==MoveType.Idle) {

            moveType = MoveType.Move;
            while (Mathf.Abs( Mathf.Abs(transform.eulerAngles.z) - Mathf.Abs(_targetAngle%360)) > 0.1f)
            {
                Debug.Log("自己的angle=>" + transform.eulerAngles.z + "絕對值=>" + Mathf.Abs(transform.eulerAngles.z));
                Debug.Log("目標的angle=>" + _targetAngle + "絕對值=>" + Mathf.Abs(_targetAngle % 360));

                var angleZ= Mathf.MoveTowardsAngle(transform.eulerAngles.z, _targetAngle, Time.deltaTime * speed*10);
                transform.eulerAngles = new Vector3(0, 0, angleZ);
                yield return null;
            }
            moveType = MoveType.Idle;
        }
        else
        {
            Debug.Log("移動中 無法變更位置");
        }
    }

    public enum MoveType
    {
        Idle,
        Move,
        Run
    }
}



[CustomEditor(typeof(Move))]
public class MoveEditor : Editor
{
    private Move tar;

    private SerializedProperty targetAngleProp;
    private SerializedProperty speedProp;
    private SerializedProperty moveTypeProp;

    private void OnEnable()
    {
        tar = (Move)target;
        targetAngleProp = serializedObject.FindProperty("targetAngle");
        speedProp = serializedObject.FindProperty("speed");
        moveTypeProp = serializedObject.FindProperty("moveType");
    }

    public override void OnInspectorGUI()
    {
        //base.OnInspectorGUI();
        EditorGUI.BeginDisabledGroup(true);
        EditorGUILayout.ObjectField("Script", MonoScript.FromMonoBehaviour(tar), typeof(Move), false);
        EditorGUI.EndDisabledGroup();
        EditorGUILayout.PropertyField(targetAngleProp);
        EditorGUILayout.PropertyField(speedProp);
        EditorGUILayout.PropertyField(moveTypeProp);

        if (GUILayout.Button("走往目標"))
        {
            tar.StartCoroutine( tar.MoveToTargetAngle(tar.TargetAngle));
        }
        serializedObject.ApplyModifiedProperties();
    }

}
