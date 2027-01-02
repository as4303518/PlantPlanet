using Common.Support;
using Cysharp.Threading.Tasks;
using PlantPlanet.Common;
using PlantPlanet.Support;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace YKO.Common.UI
{
    /// <summary>
    /// 場景管理腳本
    /// </summary>
    public class GameSceneManager : SingletonMonoBehaviourNoDestroy<GameSceneManager>
    {
        public class SceneInfo
        {
            public string sceneName;
            public bool isMainScene;
        }

        public class SceneRecord
        {
            public string sceneName;
            public object scnenParam;
        }

        private static object sceneParam { get; set; }

        public bool IsSceneLoading { get; private set; } = false;

        public object GetSceneParam()
        {
            return sceneParam;
        }

        private List<SceneInfo> sceneInfoList = new List<SceneInfo>();

        public List<SceneRecord> sceneRecordList = new List<SceneRecord>();

        /// <summary>
        /// 取得當前Scene
        /// </summary>
        /// <returns></returns>
        public SceneInfo GetLastSceneInfo()
        {
            if (sceneInfoList.Count > 0)
                return sceneInfoList[sceneInfoList.Count - 1];
            return null;
        }

        /// <summary>
        /// 重設當前Scene的Param
        /// </summary>
        /// <param name="scnenParam"></param>
        public void SetCurSceneRecord(object scnenParam)
        {
            if (sceneRecordList.Count > 0)
                sceneRecordList[sceneRecordList.Count - 1].scnenParam = scnenParam;
        }

        private int defaultSceneFrameRate = 60;
        private const int defaultSceneVSync = 0;
        private new void Awake()
        {
            base.Awake();

            SceneManager.activeSceneChanged += OnActiveSceneChanged;
            SceneManager.sceneLoaded += OnSceneLoaded;
            SceneManager.sceneUnloaded += OnSceneUnloaded;

            QualitySettings.vSyncCount = defaultSceneVSync;

           /* int fps = PlayerPrefs.GetInt(PlayerPrefsKeys.TARGET_FPS, 60);
            defaultSceneFrameRate = fps;
           */
            Application.targetFrameRate = defaultSceneFrameRate;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }

        private void OnActiveSceneChanged(Scene preChangedScene, Scene postChangedScene)
        {
            if (defaultSceneVSync != QualitySettings.vSyncCount || defaultSceneFrameRate != Application.targetFrameRate)
            {
                QualitySettings.vSyncCount = defaultSceneVSync;
                Application.targetFrameRate = defaultSceneFrameRate;
            }
            if (Screen.sleepTimeout != SleepTimeout.NeverSleep)
            {
                Screen.sleepTimeout = SleepTimeout.NeverSleep;
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            SceneManager.SetActiveScene(scene);
        }

        private void OnSceneUnloaded(Scene scene)
        {
            
        }

        /// <summary>
        /// 讀取場景
        /// </summary>
        /// <param name="sceneName">場景名稱</param>
        /// <param name="param">帶入參數</param>
        /// <param name="isMainScene">是否為MainScene</param>
        /// <param name="callback">回調</param>
        public void LoadScene(string sceneName, object param = null, bool isMainScene = false, UnityAction callback = null)
        {
            LoadSceneAsync(sceneName, param, isMainScene, () =>
            {
                callback?.Invoke();
            }).Forget();
        }

        /// <summary>
        /// 讀取場景（異步）
        /// </summary>
        /// <param name="sceneName">場景名稱</param>
        /// <param name="param">帶入參數</param>
        /// <param name="isMainScene">是否為MainScene</param>
        /// <param name="callback">回調</param>
        private async UniTask LoadSceneAsync(string sceneName, object param, bool isMainScene, UnityAction callback)
        {
            CommonFXPool.Instance?.ReturnAllActive();
            PopupManager.Instance?.ReleaseScenePopups();
            CommonUIPool.Instance?.ClearAllIdle();

            sceneParam = null;
            sceneInfoList.Clear();
            SetSceneInfo(sceneName, isMainScene);

           await SceneManager.LoadSceneAsync(sceneName);

            sceneParam = param;

            callback?.Invoke();
        }

        /// <summary>
        /// 新增場景
        /// </summary>
        /// <param name="sceneName">場景名稱</param>
        /// <param name="param">帶入參數</param>
        /// <param name="isMainScene">是否為MainScene</param>
        /// <param name="callback">回調</param>
        public void AddScene(string sceneName, object param = null, bool isMainScene = false, bool isLongLoading = true, UnityAction callback = null)
        {
            AddSceneAsync(sceneName, param, isMainScene, isLongLoading, () =>
            {
                callback?.Invoke();
            }).Forget();
        }

        /// <summary>
        /// 回上一場景
        /// </summary>
        /// <param name="callback"></param>
        public void BackScene(UnityAction callback = null)
        {
            if (sceneRecordList.Count > 1)
            {
                // 移除掉當前場景紀錄
                sceneRecordList.RemoveAt(sceneRecordList.Count - 1);
               var recode = SkipScene();

                AddSceneAsync(recode.sceneName, recode.scnenParam, false, true, () =>
                {
                    callback?.Invoke();
                }).Forget();
            }
            else
            {
                AddScene(SceneName.MyPage.ToString(), null, false, true, callback);
            }
        }
        
        private SceneRecord SkipScene()
        {
            var recode = sceneRecordList[sceneRecordList.Count - 1];
            sceneRecordList.RemoveAt(sceneRecordList.Count - 1);
            // 跳過Battle
           /* if (recode.sceneName == SceneConst.SceneName.BattleScene ||
                // 跳過Story
                recode.sceneName == SceneConst.SceneName.StoryScene ||
                // 跳過相同的Scene
                recode.sceneName == sceneInfoList[sceneInfoList.Count - 1].sceneName)
            {
                recode = SkipScene();
            }*/

            return recode;
        }

        /// <summary>
        /// 新增場景（異步）
        /// </summary>
        /// <param name="sceneName">場景名稱</param>
        /// <param name="param">帶入參數</param>
        /// <param name="isMainScene">是否為MainScene</param>
        /// <param name="callback">回調</param>
        private async UniTask AddSceneAsync(string sceneName, object param, bool isMainScene, bool isLongLoading, UnityAction callback)
        {
            IsSceneLoading = true;

            if (isLongLoading)
            {
               // MainManager.Instance.ShowLoading(true);
                await UniTask.WaitForSeconds(1.5f);
            }

            if (ContainsScene(sceneName))
            {
                sceneParam = param;
                ChangeMenuInSameScene(sceneName);
                //  yield return  UnloadSceneAsync(sceneName, () => AddScene(sceneName, param, isMainScene));

                return;
            }

            sceneParam = null;
            SetSceneInfo(sceneName, isMainScene);
            if (sceneName == SceneName.MyPage.ToString()) sceneRecordList.Clear();

            await SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);

            sceneRecordList.Add(new SceneRecord() { sceneName = sceneName, scnenParam = param });

            sceneParam = param;

            callback?.Invoke();
        }

        /// <summary>
        /// 移除當前場景之外的其他場景（異步）
        /// </summary>
        /// <param name="callback">回調</param>
        public async UniTask UnloadOtherSceneAsync(UnityAction callback = null)
        {
            string activeSceneName = SceneManager.GetActiveScene().name;
            var unloadSceneList = sceneInfoList.Where(x => x.isMainScene == false && x.sceneName != activeSceneName).ToList();

            foreach (SceneInfo unloadScene in unloadSceneList)
            {
                if (SceneManager.GetSceneByName(unloadScene.sceneName) != null)
                {
                    await UnloadSceneAsync(unloadScene.sceneName, null);
                    //SpineAreaManager.Instance.DestroySpineForScene(unloadScene.sceneName);
                }
            }

            sceneInfoList.RemoveAll(x => x.isMainScene == false && x.sceneName != activeSceneName);

            callback?.Invoke();
        }

        /// <summary>
        /// 移除場景（異步）
        /// </summary>
        /// <param name="sceneName">場景名稱</param>
        /// <param name="callback">回調</param>
        private async UniTask UnloadSceneAsync(string sceneName, UnityAction callback)
        {
            CommonFXPool.Instance?.ReturnAllActive();
            PopupManager.Instance?.ReleaseScenePopups();

            AsyncOperation asyncOperation = SceneManager.UnloadSceneAsync(sceneName);
            while (!asyncOperation.isDone)
            {
                await UniTask.Yield();
            }

            // 釋放記憶體
            //GC.Collect();
            //GC.WaitForPendingFinalizers();
            //GC.Collect();

            sceneInfoList.Remove(sceneInfoList.FirstOrDefault(v => v.sceneName == sceneName));
            callback?.Invoke();
        }

        /// <summary>
        /// 保存場景資訊
        /// </summary>
        /// <param name="sceneName">場景名稱</param>
        /// <param name="isMainScene">是否為MainScene</param>
        private void SetSceneInfo(string sceneName, bool isMainScene = false)
        {
            SceneInfo _sceneInfo = new SceneInfo
            {
                sceneName = sceneName,
                isMainScene = isMainScene
            };

            sceneInfoList.Add(_sceneInfo);
        }

        /// <summary>
        /// 檢查指定場景是否已在執行中
        /// </summary>
        /// <param name="sceneName">場景名稱</param>
        private bool ContainsScene(string sceneName)
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                if (SceneManager.GetSceneAt(i).name == sceneName)
                {
                    return true;
                }
            }
            return false;
        }

        
        /// <summary>
        /// 同場景轉頁面
        /// </summary>
        /// <param name="sceneName"></param>
        private void ChangeMenuInSameScene(string sceneName)
        {
            /*switch (sceneName)
            {
                case SceneConst.SceneName.MypageScene:
                    MypageScene.SceneParameter param = sceneParam as MypageScene.SceneParameter;
                    StartCoroutine(MypageScene.Instance.ChangePage(param.showPage));
                    break;
            }*/
        }
        
        public void WaitScene()
        {
            IsSceneLoading = true;
        }

        public void FinishLoadScene()
        {
            IsSceneLoading = false;
        }
    }
}

