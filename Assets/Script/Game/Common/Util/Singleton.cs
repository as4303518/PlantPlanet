using System;
using UnityEngine;

public class Singleton<T> where T : Singleton<T>
{
    static T s_instance;

    public static T Instance
    {
        get
        {
            if (s_instance == null)
            {
                s_instance = Activator.CreateInstance<T>();
                s_instance.init();
            }
            return s_instance;
        }
    }

    protected virtual void init() { }
}

public abstract class SingletonMonoBehaviour<T> : MonoBehaviour where T : SingletonMonoBehaviour<T>
{
    public static T Instance
    {
        get
        {
            return s_instance;
        }
    }

    private static T s_instance = null;
    private static int instance_count = 0;

    #region YJX.VFX
#if UNITY_EDITOR
    public void SimulateAwakeInEditor()
    {
        Awake();
    }
#endif
    #endregion

    protected virtual void Awake()
    {
        if (s_instance == null)
        {
            s_instance = this as T;
            s_instance.Init();
        }
        else
        {
            Destroy(this);
        }

        ++instance_count;
    }

    protected virtual void OnDestroy()
    {
        --instance_count;
        if (instance_count == 0)
        {
            s_instance = null;
        }
    }

    public void ForceNull()
    {
        s_instance = null;
    }

    protected virtual void Init() { }
}

public abstract class SingletonMonoBehaviourNoDestroy<T> : MonoBehaviour where T : SingletonMonoBehaviourNoDestroy<T>
{
    public static T Instance
    {
        get
        {
            return s_instance;
        }
    }

    private static T s_instance = null;

    protected virtual void Awake()
    {
        if (s_instance == null)
        {
            DontDestroyOnLoad(gameObject);
            s_instance = this as T;
            Init();
        }
        else
        {
            Destroy(this);
        }
    }

    protected virtual void Init() { }

    public static void ReleaseInstance()
    {
        if (s_instance != null)
        {
            Destroy(s_instance);
            s_instance = null;
        }
    }
}

public abstract class SingletonMonoBehaviourAutoCreateNoDestroy<T> : MonoBehaviour where T : SingletonMonoBehaviourAutoCreateNoDestroy<T>
{
    private static T s_instance = null;

    public static T Instance
    {
        get
        {
            if (s_instance != null)
            {
                return s_instance;
            }

            CreateInstance();
            return s_instance;
        }
    }

    protected virtual void Awake()
    {
        DontDestroyOnLoad(gameObject);
        if (s_instance == null)
        {
            s_instance = this as T;
            Init();
        }
        else
        {
            Destroy(this);
        }
    }

    protected virtual void Init() { }

    public static void CreateInstance()
    {
        if (s_instance != null)
        {
            return;
        }

        GameObject singletonObject = SingletonGameObject.getObject();
        if (singletonObject == null)
        {
            return;
        }

        DontDestroyOnLoad(singletonObject);

        T[] objList = GameObject.FindObjectsOfType(typeof(T)) as T[];
        if (objList.Length == 0)
        {
            singletonObject.AddComponent<T>();
        }
        else if (objList.Length > 1)
        {
           // YKO.Logger.ConsoleLog.Log("You have more than one " + typeof(T).Name + " in the scene. You only need 1, it's a singleton!");
            foreach (T item in objList)
            {
                Destroy(item);
            }
        }
    }

    public static void ReleaseInstance()
    {
        if (s_instance != null)
        {
            Destroy(s_instance);
            s_instance = null;
        }
    }
}

class SingletonGameObject
{
    const string s_objName = "SingletonObject";
    static GameObject s_SingletonObject = null;

    public static GameObject getObject()
    {
        if (s_SingletonObject == null)
        {
            s_SingletonObject = GameObject.Find(s_objName);
            if (s_SingletonObject == null)
            {
                //YKO.Logger.ConsoleLog.Log("CreateInstance");
                s_SingletonObject = new GameObject(s_objName);
            }
        }
        return s_SingletonObject;
    }

    public static void destroyObject()
    {
        if (s_SingletonObject != null)
        {
            GameObject.DestroyImmediate(s_SingletonObject);
            s_SingletonObject = null;
        }
    }
}

