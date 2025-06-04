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
}