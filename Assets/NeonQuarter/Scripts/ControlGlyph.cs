using UnityEngine;
using UnityEngine.UI;

namespace NeonQuarter
{
    /// <summary>Scalable pedal and shift silhouettes with no raycast interception.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class ControlGlyph : MaskableGraphic
    {
        private string symbol;
        public void Configure(string value){symbol=value;raycastTarget=false;SetVerticesDirty();}
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();Rect r=rectTransform.rect;float size=Mathf.Min(r.width,r.height);
            Vector2 c=r.center;
            Color metal=symbol=="GAS"?new Color(1,.78f,.36f):new Color(.62f,.75f,.81f);
            if(symbol=="+"||symbol=="-")
            {
                float direction=symbol=="+"?1:-1;
                for(int i=0;i<2;i++)
                {
                    float y=(i*.27f-.13f)*size;
                    CockpitDial.Line(vh,c+new Vector2(-size*.25f,y-direction*size*.12f),c+new Vector2(0,y+direction*size*.12f),metal,4);
                    CockpitDial.Line(vh,c+new Vector2(0,y+direction*size*.12f),c+new Vector2(size*.25f,y-direction*size*.12f),metal,4);
                }
                return;
            }
            bool brake=symbol=="BRAKE";
            float w=r.width*(brake?.87f:.67f),h=r.height*(brake?.60f:.92f);
            Quad(vh,new Rect(c.x-w/2,c.y-h/2,w,h),metal);
            Quad(vh,new Rect(c.x-w/2+3,c.y-h/2+3,w-6,h-6),new Color(.08f,.14f,.18f));
            for(int i=0;i<4;i++)
            {
                float y=c.y-h*.3f+i*h*.2f;
                CockpitDial.Line(vh,new Vector2(c.x-w*.30f,y),new Vector2(c.x+w*.30f,y),metal,3);
            }
        }
        private static void Quad(VertexHelper vh,Rect r,Color color)
        {
            int n=vh.currentVertCount;
            vh.AddVert(new Vector2(r.xMin,r.yMin),color,Vector2.zero);vh.AddVert(new Vector2(r.xMin,r.yMax),color,Vector2.zero);
            vh.AddVert(new Vector2(r.xMax,r.yMax),color,Vector2.zero);vh.AddVert(new Vector2(r.xMax,r.yMin),color,Vector2.zero);
            vh.AddTriangle(n,n+1,n+2);vh.AddTriangle(n,n+2,n+3);
        }
    }
}

