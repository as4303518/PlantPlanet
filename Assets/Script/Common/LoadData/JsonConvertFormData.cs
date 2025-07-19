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
            await ExportJsonToClass(FileName,ArchitectureFixedData.staticArchitectureDictionary);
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
        /// 輸出class 為json檔案
        /// </summary>
        /// <returns></returns>
        public async UniTask ExportJsonToClass(string fileName,object content)
        {
            var path=string.Format( ResourcesPath.JsonFixedDataPath,fileName);

            if (File.Exists(path)) 
            {
                uint nameAddition = 0;

                while (File.Exists(path+"_"+nameAddition))
                {
                    nameAddition++;
                }
                path = path+"_"+nameAddition;
            }
            //Debug.Log("��X�ɮ�=>" + path);
            var text=JsonConvert.SerializeObject(content);

            using (var fs = new FileStream(path, FileMode.OpenOrCreate)) 
            {
                using (var sw=new StreamWriter(new BufferedStream(fs), System.Text.Encoding.UTF8)) 
                {
                    await sw.WriteAsync(text);
                    await sw.FlushAsync();
                    sw.Close();
                }
            }
            //Debug.Log("��X���\=>" + path);
        }

        /// <summary>
        /// �qjson��oclass
        /// </summary>
        /// <typeparam name="T">Any Class</typeparam>
        /// <param name="fileName">Json File Name</param>
        /// <param name="cb">CallBack</param>
        /// <returns></returns>
        public async UniTask ImportJsonToClass<T>(string fileName, Action<T> cb)
        {
            var path = string.Format(ResourcesPath.JsonFixedDataPath, fileName);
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
                    Debug.LogError("���s�b���ɮ�=>" + path);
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
