using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.ResourceManagement.AsyncOperations;
using System;
using System.Linq;
using UnityEngine.SceneManagement;
using Cysharp.Threading.Tasks;

namespace PlantPlanet.Support
{
    public static class LoadAssetManager ////管理資源，釋放資源，加載資源
    {

        public static Dictionary<string, AssetStorageData> AssetsList = new Dictionary<string, AssetStorageData>();
        /// <summary>
        /// 紀錄執行過的場景,非記錄順序
        /// </summary>
        public static List<SceneInfoFormAddressable> SceneList = new List<SceneInfoFormAddressable>();

        private static List<AddressLabel> TitleRecond = new List<AddressLabel>();

        private static bool MainLoadAssets = false;

        #region 加載已定資源的func(根據不同Project有所調整
        /// <summary>
        /// 初始化
        /// </summary>
        /// <returns></returns>
        public async static UniTask Init()
        {
            await UpdateReomteData();

            // yield return LoadingGameData();
            await ForegroundLoading();

        }
        /// <summary>
        /// 檢查版本包更新
        /// </summary>
        /// <returns></returns>
        private async static UniTask UpdateReomteData()
        {
            // Addressables.ClearResourceLocators();

            //  yield return PopupManager.Instance.OpenLoading();
            var init = Addressables.InitializeAsync();


            await UniTask.WaitUntil(() => init.IsDone);//初始化

            var handle = Addressables.CheckForCatalogUpdates(false);

            await UniTask.WaitUntil(() => handle.IsDone);//檢查檔案版本，並把資料回傳result

            if (handle.Status == AsyncOperationStatus.Succeeded)
            {

                List<string> catalogs = handle.Result;

                if (catalogs != null && catalogs.Count > 0)//檢查是否有更新
                {

                    var updateHandle = Addressables.UpdateCatalogs(catalogs, false);

                    await UniTask.WaitUntil(() => updateHandle.IsDone);

                    foreach (var item in updateHandle.Result)
                    {
                        float finishCount = 0;

                        foreach (var key in item.Keys)
                        {

                            var size = Addressables.GetDownloadSizeAsync(key);
                            await UniTask.WaitUntil(() => size.IsDone);
                            var temp = Addressables.DownloadDependenciesAsync(key);

                            Debug.Log("catalog item==>" + item + "總數量是==>" + item.Keys.Count() + "完成數量是==>" + finishCount + "<<=catalog key2==>" + key);
                            Debug.Log("趴數顯示===>" + (finishCount / (float)item.Keys.Count()));
                            Debug.Log("實際趴數顯示===>" + (finishCount / (float)item.Keys.Count()) + temp.GetDownloadStatus().Percent);

                            while (!temp.IsDone)//LoadBar percentage
                            {
                                //    MainManager.Instance.ShowLoading();
                                //  PopupManager.Instance.mLoadingPopup.GetComponent<LoadingPopup>().SetBar((finishCount / (float)item.Keys.Count()) + temp.GetDownloadStatus().Percent);
                                await UniTask.Yield();
                            }
                            finishCount += 1;
                        }
                    }
                    Debug.Log("download update catalog success");
                }
                else
                {
                    //  PopupManager.Instance.mLoadingPopup.GetComponent<LoadingPopup>().SetBar(1f);
                    Debug.Log("dont need update catalog");
                }
            }
            else
            {
                Debug.Log("Loading is Fail");
                //   PopupManager.Instance.mLoadingPopup.GetComponent<LoadingPopup>().SetBar(0);
            }
        }

        /// <summary>
        /// 前景運行(跑條加載
        /// </summary>
        /// <returns></returns>
        public async static UniTask ForegroundLoading()
        {
            await LoadAssetOfTitle<AudioClip>(AddressLabel.Audio.ToString(), (v, allCount) =>
            {
                // PopupManager.Instance.mLoadingPopup.GetComponent<LoadingPopup>().SetBar(rate);
            }, true);
        }

        /// <summary>
        /// 後臺運行
        /// </summary>
        /// <returns></returns>
        public async static UniTask BackgroundLoading()
        {

            await LoadAssetOfTitle<Sprite>(AddressLabel.Sprite.ToString(), (v,allCount) =>
            {

            }, false);
            await LoadAssetOfTitle<GameObject>(AddressLabel.Prefab.ToString(), (v, allCount) =>
            {

            }, false);
            await LoadAssetOfTitle<Material>(AddressLabel.Material.ToString(), (v, allCount) =>
            {

            }, false);

        }
        #endregion


        #region 加載Addressable資源的Func
        /// <summary>
        /// 根據標題上addressable加載resources 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="labelName"></param>
        /// <param name="cb"></param>
        /// <param name="MainLoad"></param>
        /// <returns></returns>
        public async static UniTask LoadAssetOfTitle<T>(string labelName, Action<T,int> cb = null, bool MainLoad = true) where T : UnityEngine.Object
        {
            List<string> pathList = new List<string>();

            await GetResourceLocations(labelName, (_list) => { pathList = _list; });

            for (int i = 0; i < pathList.Count; i++)
            {
                if (MainLoad)
                {
                    await UniTask.WaitUntil(() => !MainLoadAssets);
                }
                await LoadAsset<T>(pathList[i], (v) =>
                {
                    if (cb!=null) {
                        cb(v,pathList.Count);
                    }
                }, MainLoad);
            }
        }

        /// <summary>
        ///  Addressable加載資源
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="GameObjectName"></param>
        /// <param name="cb"></param>
        /// <param name="MainLoad"></param>
        /// <returns></returns>
        public async static UniTask LoadAsset<T>(string GameObjectName, Action<T> cb, bool MainLoad = true) where T : UnityEngine.Object
        {
            if (MainLoad)
            {
                MainLoadAssets = true;
            }

            Type MyType = typeof(T);

            //已有儲存該物體
            if (AssetsList.ContainsKey(GameObjectName))
            {
                if (MyType == AssetsList[GameObjectName].mType)
                {
                    cb((T)AssetsList[GameObjectName].mAsset);
                    AssetsList[GameObjectName].Count += 1;
                }
                else
                {
                    cb(null);
                }
            }
            else //否則加載
            {
                AsyncOperationHandle<T> loadObject = Addressables.LoadAssetAsync<T>(GameObjectName);
                if (MainLoad)
                {
                    while (!loadObject.IsDone)
                    {
                        await UniTask.Yield();
                    }

                    if (!AssetsList.ContainsKey(GameObjectName))
                    {
                        AssetsList.Add(GameObjectName, new AssetStorageData(loadObject, typeof(T), loadObject.Result));
                        cb(loadObject.Result);
                    }
                    else
                    {
                        //Debug.Log("已存在相同的鍵值在字典=>" + GameObjectName);
                        cb(AssetsList[GameObjectName].mAsset as T);
                    }

                }
                else
                {
                    loadObject.Completed += (result) =>
                    {
                        if (result.Status == AsyncOperationStatus.Succeeded && !AssetsList.ContainsKey(GameObjectName))
                        {
                            AssetsList.Add(GameObjectName, new AssetStorageData(result, typeof(T), result.Result));
                            cb(result.Result);
                        }
                        else
                        {
                            cb(AssetsList[GameObjectName].mAsset as T);
                        }
                    };

                }
            }
            if (MainLoad)
            {
                MainLoadAssets = false;
            }
        }

        #endregion



        #region 場景加載
        /// <summary>
        /// 加載所有標籤為Scene的場景
        /// </summary>
        /// <returns></returns>
        public async static UniTask DownloadAllLoadScene()
        {
            // Addressables.UnloadSceneAsync("Scene");
            AsyncOperationHandle Scenes = Addressables.DownloadDependenciesAsync("Scene");
            await UniTask.WaitUntil(() => Scenes.IsDone);
        }
        /// <summary>
        /// 直接加載場景
        /// </summary>
        /// <param name="sceneName"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public async static UniTask LoadSceneOfName(string sceneName, object param=null)//通常全部重製時會調用,直接加載
        {
            var mEnum = Enum.Parse<SceneName>(sceneName);
            await LoadSceneOfName(mEnum, param);
        }

        /// <summary>
        /// 直接加載場景
        /// </summary>
        /// <param name="sceneName"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public async static UniTask LoadSceneOfName(SceneName sceneName, object param = null)//通常全部重製時會調用,直接加載
        {

            await ClearAllScene();
            SceneInfo info=SceneInfoDictionary.GetSceneInfo(sceneName);
            //var loadScene = Addressables.LoadSceneAsync("Assets/Scenes/" + sceneName + ".unity", LoadSceneMode.Single);
            var loadScene = Addressables.LoadSceneAsync(info.name, LoadSceneMode.Single);
            await UniTask.WaitUntil(() => loadScene.IsDone);
            SceneList.Add(new SceneInfoFormAddressable(info.name, loadScene.Result, param,info.isMain));
        }
        /// <summary>
        /// 加載Scene 透過Scene名稱
        /// </summary>
        /// <param name="sceneName"></param>
        /// <returns></returns>
        public async static UniTask LoadAddSceneOfNameToAdd(string sceneName,object param=null, bool releaseNotMainScene = false)
        {
            var mEnum=Enum.Parse<SceneName>(sceneName);
            await LoadAddSceneOfNameToAdd(mEnum, param, releaseNotMainScene);
        }

        /// <summary>
        /// 加載Scene 透過Scene名稱
        /// </summary>
        /// <param name="sceneName"></param>
        /// <returns></returns>
        public async static UniTask LoadAddSceneOfNameToAdd(SceneName sceneName, object param = null,bool releaseNotMainScene = false)
        {
            if (IsHaveContainOfScene(sceneName))
            {
                await UnLoadAddSceneOfName(sceneName, releaseNotMainScene);
            }
            SceneInfo info = SceneInfoDictionary.GetSceneInfo(sceneName);
            //var loadScene = Addressables.LoadSceneAsync("Assets/Scenes/" + sceneName + ".unity", LoadSceneMode.Additive);
            var loadScene = Addressables.LoadSceneAsync(info.name, LoadSceneMode.Additive);
            await UniTask.WaitUntil(() => loadScene.IsDone);
            SceneList.Add(new SceneInfoFormAddressable(info.name, loadScene.Result, param,info.isMain));
        }

        /// <summary>
        /// 釋放指定名稱的場景
        /// </summary>
        /// <param name="sceneName"></param>
        /// <returns></returns>
        public async static UniTask UnLoadAddSceneOfName(string sceneName, bool releaseNotMainScene =false)
        {
            var mEnum = Enum.Parse<SceneName>(sceneName);
            await UnLoadAddSceneOfName(mEnum, releaseNotMainScene);
         }

        /// <summary>
        /// 釋放指定名稱的場景
        /// </summary>
        /// <param name="sceneName"></param>
        /// <returns></returns>
        public async static UniTask UnLoadAddSceneOfName(SceneName sceneName,bool releaseNotMainScene=false)
        {
            var sceneInstanceInfo = GetSceneInfoFormName(sceneName);

            if (!sceneInstanceInfo.isMainScene && releaseNotMainScene == true)
            {
                var unLoadScene = Addressables.UnloadSceneAsync(sceneInstanceInfo.sceneInstance);
                await UniTask.WaitUntil(() => unLoadScene.IsDone);
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                SceneList.Remove(GetSceneInfoFormName(sceneName));
            }
        }
        /// <summary>
        /// 移除當前場景之外的其他場景
        /// </summary>
        /// <returns></returns>
        private async static UniTask ClearAllScene(Action cb=null)
        {
            string activeSceneName = SceneManager.GetActiveScene().name;
            var releaseScene = SceneList.Where(info=>!info.isMainScene&&info.sceneName!= activeSceneName);

            foreach (var v in releaseScene)
            {
                var load = Addressables.UnloadSceneAsync(v.sceneInstance);
                await UniTask.WaitUntil(() => load.IsDone);
            }
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            SceneList.RemoveAll(info => !info.isMainScene && info.sceneName != activeSceneName);
            cb?.Invoke();
        }

        /// <summary>
        /// 根據場景名稱獲取場景的訊息
        /// </summary>
        /// <param name="sceneName"></param>
        /// <returns></returns>
        public static SceneInfoFormAddressable GetSceneInfoFormName(SceneName sceneName)
        {
            SceneInfoFormAddressable sceneInstanceInfo = null;

            SceneInfo sceneInfo=SceneInfoDictionary.GetSceneInfo(sceneName);

            sceneInstanceInfo = SceneList.Find(info => info== sceneInfo.name);
            if (sceneInstanceInfo!=null) {
                return sceneInstanceInfo;
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// 獲取傳遞的Param
        /// </summary>
        /// <param name="keyName"></param>
        /// <returns></returns>
        public static object GetSceneParam(SceneName sceneName)
        {
            return GetSceneInfoFormName(sceneName).param;
        }


        /// <summary>
        /// 修改指定sceneName的param
        /// </summary>
        /// <param name="sceneName"></param>
        /// <param name="param"></param>
        public static void SetSpecifySceneRecord(SceneName sceneName,object param)
        {
            SceneInfoFormAddressable info= GetSceneInfoFormName(sceneName);
            info.param = param;
        }
        /// <summary>
        /// 檢查是否已經調用過該場景未釋放
        /// </summary>
        /// <param name="AssetPath"></param>
        /// <returns></returns>
        public static bool IsHaveContainOfScene(SceneName sceneName)//檢查是否已經調用過類似的場景
        {

            if (SceneList.Contains(GetSceneInfoFormName(sceneName)))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        #endregion



        #region 獲得加載Addressable資產的路徑
        //通常為通過Label加載所用,獲得物件路徑,才可以把複數加載的物件存進AssetList裡面

        /// <summary>
        /// 透過標籤獲得所有資產的路徑
        /// </summary>
        /// <param name="labels"></param>
        /// <param name="cb"></param>
        /// <returns></returns>
        public async static UniTask GetResourceLocations(AddressLabel[] labels, Action<List<string>> cb)
        {
            List<string> strList = new List<string>();

            foreach (AddressLabel tab in labels)
            {
                strList.Add(tab.ToString());
            }
            await GetResourceLocations(strList.ToArray(), cb);
        }

        public async static UniTask GetResourceLocations(AddressLabel label, Action<List<string>> cb)
        {
            await GetResourceLocations(label.ToString(), cb);

        }

        /// <summary>
        /// 透過複數標題 獲得該標題所有檔案的路徑名稱
        /// </summary>
        /// <param name="labels"></param>
        /// <param name="cb"></param>
        /// <returns></returns>
        public async static UniTask GetResourceLocations(string[] labels, Action<List<string>> cb)
        {
            List<string> AsyncDownloadPaths = new List<string>();
            for (int i = 0; i < labels.Length; i++)
            {
                await GetResourceLocations(labels[i], (list) =>
                {
                    AsyncDownloadPaths.AddRange(list);
                    // foreach (string str in list)
                    // {
                    //     AsyncDownloadPaths.Add(str);
                    // }
                });
            }
            cb(AsyncDownloadPaths);
        }

        /// <summary>
        /// 透過標題 獲得該標題所有檔案的路徑名稱
        /// </summary>
        /// <param name="label"></param>
        /// <param name="cb"></param>
        /// <returns></returns>
        public async static UniTask GetResourceLocations(string label, Action<List<string>> cb)
        {
            var NameLists = Addressables.LoadResourceLocationsAsync(label);

            List<string> AsyncDownloadPaths = new List<string>();

            await NameLists;

            // Debug.Log("偵測到的數量===>" + NameLists.Result.Count);

            if (NameLists.Status == AsyncOperationStatus.Succeeded)
            {
                foreach (var location in NameLists.Result)
                {
                    AsyncDownloadPaths.Add(location.PrimaryKey);
                    // Debug.Log("路徑==> " + location.PrimaryKey);
                }
                cb(AsyncDownloadPaths);
            }
            else
            {
                cb(AsyncDownloadPaths);
                Debug.LogError("錯誤的加載Key=> " + label);
            }
        }
        #endregion




        #region 釋放物件

        /// <summary>
        /// 釋放記憶體
        /// </summary>
        /// <param name="label"></param>
        /// <returns></returns>
        public async static UniTask ReleaseAssetOfTitle(AddressLabel label)
        {
            if (TitleRecond.Contains(label))
            {
                List<string> titlePathList = new List<string>();
                await GetResourceLocations(label, (list) =>
                {
                    titlePathList = list;
                });
                TitleRecond.Remove(label);
                titlePathList.ForEach(v =>
                {
                    ReleaseAssetOfPath(v);
                });
            }
        }
        /// <summary>
        /// 釋放該物件
        /// </summary>
        /// <param name="releasePath"></param>
        public static void ReleaseAssetOfPath(string releasePath)
        {
            Addressables.Release(AssetsList[releasePath].mHandle);
            AssetsList.Remove(releasePath);
        }

        /// <summary>
        /// 檢查是否已經調用過該物件
        /// </summary>
        /// <param name="AssetPath"></param>
        /// <returns></returns>
        public static bool IsHaveContain(string AssetPath)//檢查是否已經調用過類似的物件
        {

            if (AssetsList.ContainsKey(AssetPath))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static void ClearLocalCahc(AddressLabel TitleGroup)
        {
            ClearLocalCahc(TitleGroup.ToString());
            
        }
        /// <summary>
        /// 清除本地緩存
        /// </summary>
        /// <param name="ResPathName"></param>
        public static void ClearLocalCahc(string ResPathName)
        {
            Debug.Log("已清除本地資料" + ResPathName);
            Addressables.ClearDependencyCacheAsync(ResPathName);
        }

        #endregion
        /// <summary>
        /// 存放addressable加載後的資產資料
        /// </summary>
        public class AssetStorageData
        {
            public AsyncOperationHandle mHandle;//如用標題加載的物件,此選項為null的
            public object mAsset = null;//生成的物件
            public string Label;//呼叫資產的標籤(群體的透過title,單體的是)
            public Type mType;//資產的類型
            public int Count = 0;
            public void AddUseCount()
            {
                Count++;

            }
            public void ReduceUseCount()
            {
                Count--;
            }
            public int GteCount()
            {
                return Count;
            }

            public AssetStorageData(Type _mType, string LabelTag, object asset)//透過標題下載的物件,沒有handle
            {
                Label = LabelTag;
                mType = _mType;
                mAsset = asset;
                Count += 1;
            }

            public AssetStorageData(AsyncOperationHandle handle, Type _mType, object asset)//紀錄單個物件
            {
                mHandle = handle;
                mType = _mType;
                mAsset = asset;
                Count += 1;
            }

            public AssetStorageData(AsyncOperationHandle handle, Type _mType, string LabelTag)//紀錄標題的handle
            {
                mHandle = handle;
                mType = _mType;
                Label = LabelTag;
                Count += 1;
            }

        }

        /// <summary>
        /// 存放addressable加載後的場景資料
        /// </summary>
        public class SceneInfoFormAddressable
        {
            public string sceneName = "";
            public   SceneInstance sceneInstance;
            public bool isMainScene=false;
            public object param;
            public SceneInfoFormAddressable(string _sceneName, SceneInstance _sceneInstance,object _param,bool _isMainScene=false)
            {
                
                sceneName = _sceneName;
                sceneInstance = _sceneInstance;
                param = _param;
                isMainScene = _isMainScene;
            }
            public SceneInfoFormAddressable()
            {
            }
            /// <summary>
            /// 隱含默認為字串
            /// </summary>
            /// <param name="obj"></param>
            public static implicit operator string(SceneInfoFormAddressable obj)
            {
                return obj.sceneName;
            }

        }

    }


    public enum AddressLabel
    {
        Audio,
        Sprite,
        Prefab,
        Material,
        Scene,
        Sprite2
    }
    /// <summary>
    /// 代定(類似scene的彈窗)
    /// </summary>
     public enum PopupScene
    {
        /// <summary>
        /// 研究室 解鎖藍圖
        /// </summary>
        ResearchRoom,
        /// <summary>
        /// 家園星球列表
        /// </summary>
        HomeLandPlanetList,
        /// <summary>
        /// 星球列表(含每日任務，固定任務，家園拜訪)
        /// </summary>
        PlanetList,
        /// <summary>
        /// 百科全書(介紹材料，建築，人物，星球)
        /// </summary>
        Dictionary

    }

}