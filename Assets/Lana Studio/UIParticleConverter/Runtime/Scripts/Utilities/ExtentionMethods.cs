using System;

namespace UnityEngine.UI.Extensions
{
    public static class ExtentionMethods
    {
        public static T GetOrAddComponent<T>(this GameObject child) where T : Component
        {
            T result = child.GetComponent<T>();
            if (result == null)
            {
                result = child.AddComponent<T>();
            }
            return result;
        }

        public static bool IsPrefab(this GameObject gameObject)
        {
            if (gameObject == null)
            {
                throw new ArgumentNullException(nameof(gameObject));
            }

            return !gameObject.scene.IsValid() &&
                !gameObject.scene.isLoaded &&
                !gameObject.hideFlags.HasFlag(HideFlags.HideInHierarchy);
        }
    }
}
