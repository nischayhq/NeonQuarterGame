using UnityEngine;
using UnityEngine.UI;

namespace NeonQuarter
{
    /// <summary>Vector tachometer, rebuilt only when its displayed RPM changes.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class CockpitDial : MaskableGraphic
    {
        private float revs,target;
        private float redline=.86f;
        public void SetRedline(float value){value=Mathf.Clamp01(value);if(Mathf.Abs(value-redline)<.001f)return;redline=value;SetVerticesDirty();}
        private void Update(){float next=Mathf.MoveTowards(revs,target,Time.unscaledDeltaTime*3f);if(Mathf.Abs(next-revs)>.0001f){revs=next;SetVerticesDirty();}}
        public void SetRpm(float value)
        {
            target=Mathf.Clamp01(value);
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();Rect r=rectTransform.rect;
            Vector2 center=r.center;float radius=Mathf.Min(r.width,r.height)*.46f;
            for(int i=0;i<96;i++){float a=i*Mathf.PI*2/96,b=(i+1)*Mathf.PI*2/96;
                Segment(vh,center,a,b,0,radius*.96f,new Color(.025f,.035f,.05f));
                Segment(vh,center,a,b,radius*.96f,radius,new Color(.45f,.51f,.56f));
                Segment(vh,center,a,b,radius*.91f,radius*.94f,new Color(.12f,.18f,.22f));}
            for(int i=0;i<60;i++)
            {
                float a=(210-i*4)*Mathf.Deg2Rad,b=(210-(i+1)*4)*Mathf.Deg2Rad;
                Color shade=i>=redline*60?new Color(.94f,.22f,.18f):new Color(.64f,.75f,.80f);
                Segment(vh,center,a,b,radius*.80f,radius*.84f,shade);
                if(i%5==0)Line(vh,center+Direction(a)*radius*.79f,center+Direction(a)*radius*(i%15==0?.66f:.73f),new Color(.45f,.57f,.63f),1.5f);
            }
            float needle=(210-revs*240)*Mathf.Deg2Rad;
            Line(vh,center-Direction(needle)*radius*.12f,center+Direction(needle)*radius*.76f,new Color(1,.32f,.18f),3);
            for(int i=0;i<24;i++)Segment(vh,center,i*Mathf.PI/12,(i+1)*Mathf.PI/12,0,radius*.065f,new Color(.8f,.84f,.86f));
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

