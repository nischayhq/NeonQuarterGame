using UnityEngine;
namespace NeonQuarter
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeArea : MonoBehaviour
    {
        private Rect last;
        private Vector2 size;
        public static Rect Normalized(Rect safe,Vector2 screen)
        {
            if(screen.x<=0||screen.y<=0||safe.width<=0||safe.height<=0)return new Rect(0,0,1,1);
            float x=Mathf.Clamp01(safe.xMin/screen.x),y=Mathf.Clamp01(safe.yMin/screen.y);
            float xx=Mathf.Clamp01(safe.xMax/screen.x),yy=Mathf.Clamp01(safe.yMax/screen.y);
            if(xx<=x||yy<=y)return new Rect(0,0,1,1);
            return Rect.MinMaxRect(x,y,xx,yy);
        }
        private void Update()
        {
            Rect safe = Screen.safeArea; Vector2 current = new Vector2(Screen.width, Screen.height);
            if (safe == last && current == size) return;
            last = safe; size = current;
            var rt = (RectTransform)transform;
            var normalized=Normalized(safe,current);rt.anchorMin=normalized.min;rt.anchorMax=normalized.max;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }
    }
}
