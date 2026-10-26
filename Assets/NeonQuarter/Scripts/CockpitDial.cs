using UnityEngine;
using UnityEngine.UI;

namespace NeonQuarter
{
    /// <summary>Vector tachometer, rebuilt only when its displayed RPM changes.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class CockpitDial : MaskableGraphic
    {
        private float revs;
        public void SetRpm(float value)
        {
            value=Mathf.Clamp01(value);
            if(Mathf.Abs(value-revs)<.002f)return;
            revs=value;SetVerticesDirty();
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();Rect r=rectTransform.rect;
            Vector2 center=r.center;float radius=Mathf.Min(r.width,r.height)*.46f;
            for(int i=0;i<60;i++)
            {
                float a=(210-i*4)*Mathf.Deg2Rad,b=(210-(i+1)*4)*Mathf.Deg2Rad;
                Color shade=i<revs*60?(i<48?new Color(.25f,.84f,.72f):new Color(1,.45f,.23f)):
                    new Color(.12f,.21f,.27f);
                Segment(vh,center,a,b,radius*.86f,radius*.93f,shade);
                if(i%5==0)Line(vh,center+Direction(a)*radius*.99f,center+Direction(a)*radius*(i%15==0?1.12f:1.06f),new Color(.45f,.57f,.63f),1.5f);
            }
            float needle=(210-revs*240)*Mathf.Deg2Rad;
            Line(vh,center+Direction(needle)*radius*.75f,center+Direction(needle)*radius*.96f,new Color(1,.80f,.38f),3);
        }
        private static Vector2 Direction(float angle)=>new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
        private static void Segment(VertexHelper vh,Vector2 center,float a,float b,float inner,float outer,Color color)
        {
            int start=vh.currentVertCount;
            vh.AddVert(center+Direction(a)*inner,color,Vector2.zero);vh.AddVert(center+Direction(a)*outer,color,Vector2.zero);
            vh.AddVert(center+Direction(b)*outer,color,Vector2.zero);vh.AddVert(center+Direction(b)*inner,color,Vector2.zero);
            vh.AddTriangle(start,start+1,start+2);vh.AddTriangle(start,start+2,start+3);
        }
        internal static void Line(VertexHelper vh,Vector2 a,Vector2 b,Color color,float width)
        {
            Vector2 delta=b-a,normal=new Vector2(-delta.y,delta.x).normalized*width*.5f;int start=vh.currentVertCount;
            vh.AddVert(a-normal,color,Vector2.zero);vh.AddVert(a+normal,color,Vector2.zero);
            vh.AddVert(b+normal,color,Vector2.zero);vh.AddVert(b-normal,color,Vector2.zero);
            vh.AddTriangle(start,start+1,start+2);vh.AddTriangle(start,start+2,start+3);
        }
    }
}
