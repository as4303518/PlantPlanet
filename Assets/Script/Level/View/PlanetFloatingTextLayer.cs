using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace PlantPlanet.Level
{
    /// <summary>
    /// 關卡星球產出漂浮文字層：負責建立、上浮淡出與維持文字正向角度
    /// </summary>
    public class PlanetFloatingTextLayer
    {
        private class Entry
        {
            public TextMeshPro tmp;
            public float elapsed;
            public float duration;
            public Vector3 velocity;
        }

        private readonly List<Entry> entries = new List<Entry>();

        /// <summary>在指定土地角度外緣生成短暫漂浮文字。</summary>
        public void Spawn(Transform planetRoot, LevelUISkin skin, float landAngle, float spawnRadius, float planetRotationZ, string text)
        {
            if (planetRoot == null || string.IsNullOrEmpty(text)) return;

            var go = new GameObject("FloatText");
            go.transform.SetParent(planetRoot, false);
            float rad = (landAngle + 90f) * Mathf.Deg2Rad;
            Vector3 dir = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f);
            go.transform.localPosition = dir * spawnRadius + new Vector3(0f, 0f, -0.35f);
            go.transform.localEulerAngles = new Vector3(0f, 0f, -planetRotationZ);

            var tmp = go.AddComponent<TextMeshPro>();
            if (skin != null && skin.font != null) tmp.font = skin.font;
            tmp.text = text;
            tmp.fontSize = 2.4f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color(1f, 0.96f, 0.65f, 1f);
            tmp.sortingOrder = 15;

            entries.Add(new Entry
            {
                tmp = tmp,
                elapsed = 0f,
                duration = 1.1f,
                velocity = dir * 0.75f,
            });
        }

        /// <summary>每幀推進所有漂浮文字的位置、透明度與正向角度。</summary>
        public void Tick(float dt, float planetRotationZ)
        {
            for (int i = entries.Count - 1; i >= 0; i--)
            {
                var ft = entries[i];
                ft.elapsed += dt;
                if (ft.elapsed >= ft.duration || ft.tmp == null)
                {
                    if (ft.tmp != null) Object.Destroy(ft.tmp.gameObject);
                    entries.RemoveAt(i);
                    continue;
                }

                ft.tmp.transform.localPosition += ft.velocity * dt;
                ft.tmp.transform.localEulerAngles = new Vector3(0f, 0f, -planetRotationZ);
                var col = ft.tmp.color;
                col.a = 1f - (ft.elapsed / ft.duration);
                ft.tmp.color = col;
            }
        }

        /// <summary>清除清單參照（星球根節點銷毀時呼叫）。</summary>
        public void Clear()
        {
            entries.Clear();
        }
    }
}
