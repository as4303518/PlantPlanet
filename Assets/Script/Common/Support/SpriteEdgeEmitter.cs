using UnityEngine;

namespace Common.Support
{
    public class SpriteEdgeEmitter : MonoBehaviour
    {
        public ParticleSystem ps;
        public SpriteRenderer spriteRenderer;
        [Range(0f, 1f)] public float cutoffY = 1f; // 控制生成高度(0=腳, 1=頭)

        void Update()
        {
                EmitFromSpriteEdges();

        }

        void EmitFromSpriteEdges()
        {
            if (spriteRenderer == null) return;

            Bounds bounds = spriteRenderer.bounds;

            // 隨機取樣一個點
            Vector3 pos = new Vector3(
                Random.Range(bounds.min.x, bounds.max.x),
                Random.Range(bounds.min.y, bounds.max.y),
                0
            );

            // 判斷是否通過 cutoff 條件
            float normalizedY = Mathf.InverseLerp(bounds.min.y, bounds.max.y, pos.y);
            if (normalizedY >= cutoffY)
            {
                var emitParams = new ParticleSystem.EmitParams();
                emitParams.position = pos - transform.position;
                ps.Emit(emitParams, 1);
            }
        }
    }
}//----------namespace