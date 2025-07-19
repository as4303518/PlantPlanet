using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PlantPlanet.Support
{
    public static class SceneInfoDictionary
    {
        public static Dictionary<SceneName, SceneInfo> SceneInfoDic = new Dictionary<SceneName, SceneInfo>() {
            {SceneName.Boot,new SceneInfo("") },
            {SceneName.Main,new SceneInfo("",true) },
            {SceneName.Title,new SceneInfo("") },
            {SceneName.MyPage,new SceneInfo("") },
            {SceneName.Game,new SceneInfo("") }
        };


        public static SceneInfo GetSceneInfo(SceneName sceneName)
        {
            if (SceneInfoDic.ContainsKey(sceneName)) 
            {
                return SceneInfoDic[sceneName];
            }
            else
            {
                return null;
            }
            
        }
    }

    public class SceneInfo
    {
        public string name;
        public bool isMain = false;
        public SceneInfo(string _name,bool _isMain=false)
        {
            name = _name;
            isMain = _isMain;
        }


    }


    public enum SceneName
    {
        Boot,//執行的基底腳本
        Main,//主要場景(包含攝影機,個個manager設置 popup,sound,loading,
        Title,
        MyPage,
        Game,
    }
}