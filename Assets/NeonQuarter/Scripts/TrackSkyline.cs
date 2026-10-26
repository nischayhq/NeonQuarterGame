using UnityEngine;
namespace NeonQuarter
{
    /// <summary>Original geometric scenery built once from the shared white pixel sprite.</summary>
    internal sealed class TrackSkyline
    {
        private const int BuildingsPerLayer=10;
        private readonly Transform[] buildings=new Transform[BuildingsPerLayer*2];
        private readonly Sprite pixel;
        private readonly Material material;
        private readonly Vector2 pixelSize;
        public TrackSkyline(Transform parent,Sprite pixel,Material material)
        {
            this.pixel=pixel;this.material=material;pixelSize=pixel.bounds.size;
            for(int layer=0;layer<2;layer++)
            for(int i=0;i<BuildingsPerLayer;i++)
            {
                int index=layer*BuildingsPerLayer+i;
                var holder=new GameObject("Skyline "+layer+" building "+i).transform;
                holder.SetParent(parent,false);buildings[index]=holder;
                float width=1.1f+(i*7%5)*.25f;
                float height=.7f+(i*3%7)*.24f;
                int order=layer==0?-18:-14;
                Color wall=layer==0?new Color(.22f,.27f,.34f):new Color(.09f,.16f,.22f);
                Block(holder,"Silhouette",width,height,0,height*.5f,order,wall);
                Block(holder,"Roof",width+.12f,.10f,0,height,order+1,wall);
                if(i%3==0)
                    Block(holder,"Aerial",.0625f,.375f,width*.25f,height+.1875f,order+1,wall);
                // Two lit window strips per building; no lights, textures or materials allocated per frame.
                Color glow=layer==0?new Color(.65f,.53f,.38f):new Color(.93f,.69f,.34f);
                for(int row=0;row<2;row++)
                    Block(holder,"Window strip "+row,width*.5f,.0625f,-width*.10f,
                        height*(.38f+row*.28f),order+2,glow);
            }
        }
        private void Block(Transform parent,string name,float width,float height,float x,float y,int order,Color color)
        {
            var go=new GameObject(name);go.transform.SetParent(parent,false);
            go.transform.localPosition=new Vector3(Snap(x),Snap(y),0);
            go.transform.localScale=new Vector3(width/pixelSize.x,height/pixelSize.y,1);
            var sr=go.AddComponent<SpriteRenderer>();
            sr.sprite=pixel;sr.sharedMaterial=material;sr.sortingOrder=order;sr.color=color;
        }
        public void Render(float halfWidth,double distance)
        {
            // The wrap boundary is beyond the viewport by more than the widest roof.
            // Buildings recycle off-screen; retry and pause follow simulation distance.
            float span=halfWidth*2+6;
            for(int layer=0;layer<2;layer++)
            {
                float speed=layer==0?.025f:.065f;
                float offset=(float)(distance*speed%span);
                for(int i=0;i<BuildingsPerLayer;i++)
                {
                    int index=layer*BuildingsPerLayer+i;
                    float x=Mathf.Repeat(i*span/BuildingsPerLayer+layer*.8f-offset,span)-span*.5f;
                    buildings[index].localPosition=new Vector3(Snap(x),layer==0?1.65f:1.05f,0);
                }
            }
        }
        private static float Snap(float value)=>Mathf.Round(value*16)/16;
    }
}
