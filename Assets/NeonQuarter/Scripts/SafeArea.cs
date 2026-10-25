using UnityEngine;
namespace NeonQuarter
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeArea : MonoBehaviour
    {
        private Rect last;
        private Vector2 size;
        private void Update()
        {
            Rect safe = Screen.safeArea; Vector2 current = new Vector2(Screen.width, Screen.height);
            if (safe == last && current == size) return;
            last = safe; size = current;
            var rt = (RectTransform)transform;
            rt.anchorMin = new Vector2(safe.xMin / current.x, safe.yMin / current.y);
            rt.anchorMax = new Vector2(safe.xMax / current.x, safe.yMax / current.y);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }
    }
}
