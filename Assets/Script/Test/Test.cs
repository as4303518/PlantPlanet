using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//[ExecuteInEditMode]
public class Test : MonoBehaviour
{
    // Start is called before the first frame update



     void OnGUI()
    {
        GUI.Box(new Rect(10, 10, 100, 90), "¬Ý?¨½¡I");
        var e = Event.current;

        switch (e.type)
        {

            case EventType.MouseDown:
                Debug.Log("ÂIÀ»·Æ¹«¤F");
                break;


        }
    }
}
