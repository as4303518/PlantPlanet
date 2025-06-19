using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PlantPlanet.Data;
using System;
using Cysharp.Threading.Tasks;

namespace PlantPlanet.Game
{
    /// <summary>
    /// 每片土地的腳本
    /// </summary>
    /// 
    public class PieceLand : MonoBehaviour
    {

        //建築資訊
        //由土地生成建築?

        /// <summary>
        /// 土地種類(可改變
        /// </summary>
        public LandKind landType;

        /// <summary>
        /// 自然資源(會被挖光 會以建築的形式做分類
        /// </summary>
        private IngredientData naturalSource;//到時候應該會是包含這個資料的建築
        /// <summary>
        /// 土地位於的角度
        /// </summary>
        public float anglePosition;

        /// <summary>
        /// 是否會阻礙通行
        /// </summary>
        public bool obstacle = false;

        public async UniTask Init(LandKind _landType, IngredientData _naturalSource, float _angle)
        {
            landType = _landType;
            naturalSource = _naturalSource;
            anglePosition = _angle;
            await UniTask.Yield(); 
        }
        /// <summary>
        /// 生成建築到土地上
        /// </summary>
        /// <returns></returns>
        public async UniTask CreateArchitectureToPiece(ArchitectureKind architecture)
        {
            await UniTask.Yield();

        }

        //必須做ingredient的硬資料 分類哪些是障礙物,哪些是甚麼種類之類


        //建築或資源樣貌(可能是自然資源的石頭之類或樹


        public IngredientKind GetSourceType()
        {
            return naturalSource.igKind;
        }
        public int GetSourceCount()
        {
            return naturalSource.count;
        }

        private void OnMouseDown()
        {
            Debug.Log("點擊土地=>"+gameObject.name);
        }

    }
    /// <summary>
    /// 土地種類
    /// </summary>
    public enum LandKind
    {
        Wild,
        Grass,
        Rock
    }

   


}//-- PlantPlanet.Game
