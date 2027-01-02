using UnityEngine;

namespace Common.Support
{
    /// <summary>
    /// 池化物件便捷擴充方法（物件皆由所屬 ComponentPool 管理，不再依賴舊全域 ObjectPoolManager）
    /// </summary>
    public static class PoolObjectStaticExpansion
    {
        /// <summary>
        /// 將直接子物件中的所有 PoolObject 安全歸還回各自所屬的物件池
        /// （包含隱藏中的子物件，不誤抓自身與多層孫物件）
        /// </summary>
        public static void AllChildsReturnToPool(this Transform parent)
        {
            if (parent == null || parent.childCount <= 0) return;

            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                if (parent.GetChild(i).TryGetComponent<PoolObject>(out var poolObj))
                {
                    poolObj.ReturnToPool();
                }
            }
        }
    }
}
