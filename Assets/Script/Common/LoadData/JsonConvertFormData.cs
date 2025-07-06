#if UNITY_EDITOR
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using PlantPlanet.Game;
using PlantPlanet.Support;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
namespace PlantPlanet._Editor
{
    public class JsonConvertFormData : MonoBehaviour
    {

        public string FileName = "";

        /// <summary>
        /// 輸出
        /// </summary>
        /// <returns></returns>
        public async UniTask Export()
        {
            await ExportJsonToClass(FileName,ArchitectureFixedData.ArchitectureDictionary);
            AssetDatabase.Refresh();
        }
        /// <summary>
        /// 輸入
        /// </summary>
        /// <returns></returns>
        public async UniTask Import<T>(string jsonFileName,Action<T>cb)
        {
            await UniTask.Yield();
        }

        /// <summary>
        /// 輸出Class到指定路徑
        /// </summary>
        /// <returns></returns>
        public async UniTask ExportJsonToClass(string fileName,object content)
        {
            var path=ResourcesPath.JsonFixedDataPath+ fileName;

            if (File.Exists(path)) 
            {
                uint nameAddition = 0;

                while (File.Exists(path+"_"+nameAddition))
                {
                    nameAddition++;
                }
                path = path+"_"+nameAddition;
            }
            path += ".json";
            Debug.Log("輸出檔案=>" + path);
            var text=JsonConvert.SerializeObject(content);

            using (var fs = new FileStream(path, System.IO.FileMode.OpenOrCreate)) 
            {
                using (var sw=new StreamWriter(new BufferedStream(fs), System.Text.Encoding.UTF8)) 
                {
                    await sw.WriteAsync(text);
                    await sw.FlushAsync();
                    sw.Close();
                }
            }
            Debug.Log("輸出成功=>" + path);
        }

        /// <summary>
        /// 從json獲得class
        /// </summary>
        /// <typeparam name="T">Any Class</typeparam>
        /// <param name="fileName">Json File Name</param>
        /// <param name="cb">CallBack</param>
        /// <returns></returns>
        public async UniTask ImportJsonToClass<T>(string fileName, Action<T> cb)
        {
            var path = ResourcesPath.JsonFixedDataPath + fileName;
            TextAsset mAssetText = null;
            try
            {

                if (File.Exists(path))
                {
                    await LoadAssetManager.LoadAsset<TextAsset>(path, res => { mAssetText = res; });
                    cb(JsonConvert.DeserializeObject<T>(mAssetText.text));
                }
                else
                {
                    Debug.LogError("不存在該檔案=>" + path);
                }

            }
            catch (Exception ex)
            {
                Debug.LogError("Appear Error" + ex);
            }
        }






    }
}

#endif
