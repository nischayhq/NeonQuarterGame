using UnityEngine;
namespace NeonQuarter
{
    /// <summary>Bounded, presentation-only objects. Parent destruction owns cleanup.</summary>
    internal sealed class TrackPresentation : System.IDisposable
    {
        private readonly Transform[] posts=new Transform[16];
        private readonly Transform edge;
        private readonly Vector2 whiteSize;
        private readonly Transform[] rims=new Transform[4];
        private readonly SpriteRenderer[] rimRenderers=new SpriteRenderer[4];
        private readonly SpriteRenderer player,rival;
        private readonly System.Collections.Generic.Dictionary<int,Sprite> wheelCache=new System.Collections.Generic.Dictionary<int,Sprite>();
        public TrackPresentation(Transform parent,Material material,Sprite white,Sprite wheel,SpriteRenderer player,SpriteRenderer rival)
        {
            this.player=player;this.rival=rival;whiteSize=white.bounds.size;
            edge=Create(parent,"Far lane edge",white,material,-4,new Color(.65f,.75f,.75f,.65f));
            for(int i=0;i<posts.Length;i++)
                posts[i]=Create(parent,"Barrier post "+i,white,material,-5,
                    i%2==0?new Color(.88f,.65f,.29f):new Color(.18f,.27f,.32f));
            for(int i=0;i<4;i++)
            {
                var body=i<2?player:rival;
                rims[i]=Create(body.transform,"Animated rim "+i,wheel,material,body.sortingOrder+1,Color.white);
                rimRenderers[i]=rims[i].GetComponent<SpriteRenderer>();
            }
        }
        private static Transform Create(Transform parent,string name,Sprite sprite,Material material,int order,Color color)
        {
            var go=new GameObject(name);go.transform.SetParent(parent,false);
            var sr=go.AddComponent<SpriteRenderer>();sr.sprite=sprite;sr.sharedMaterial=material;sr.sortingOrder=order;sr.color=color;
            return go.transform;
        }
        public void SetCar(int car,int wheelStyle)
        {
            // Use the complete authored tyre and rim, not a tiny generic centre overlay.
            PositionRims(player,0,car,wheelStyle);
            PositionRims(rival,2,1,0);
        }
        private void PositionRims(SpriteRenderer body,int offset,int car,int style)
        {
            float height=car==1?44:car==2?41:43;
            float rear=car==1?50:51,front=car==1?145:car==2?139:140;
            float y=car==2?31:32;
            var bounds=body.sprite.bounds;
            for(int i=0;i<2;i++)
            {
                float x=i==0?rear:front;
                rims[offset+i].localPosition=new Vector3(bounds.min.x+bounds.size.x*x/192f,
                    bounds.min.y+bounds.size.y*(1-y/height),0);
                var sprite=WheelSprite(car,i,style,(int)x,(int)y);
                rimRenderers[offset+i].sprite=sprite;
                rimRenderers[offset+i].color=Color.white;
                float size=bounds.size.x*24f/192f;
                rims[offset+i].localScale=new Vector3(size/sprite.bounds.size.x,size/sprite.bounds.size.y,1);
            }
        }
        private Sprite WheelSprite(int car,int axle,int style,int centerX,int topY)
        {
            int key=car*100+axle*10+style;
            if(wheelCache.TryGetValue(key,out var cached))return cached;
            string name=car==1?"muscle":car==2?"hatch":"coupe";
            var source=Resources.Load<Sprite>("Art/"+name).texture;
            const int size=24;
            var pixels=new Color[size*size];
            int centerY=source.height-topY;
            Color metal=style==2?new Color(1,.70f,.30f):style==1?new Color(.95f,.97f,1):Color.white;
            for(int y=0;y<size;y++)for(int x=0;x<size;x++)
            {
                float dx=x+.5f-size*.5f,dy=y+.5f-size*.5f;
                int sx=centerX-size/2+x,sy=centerY-size/2+y;
                if(dx*dx+dy*dy>size*size*.25f || sx<0 || sx>=source.width || sy<0 || sy>=source.height)continue;
                Color c=source.GetPixel(sx,sy);
                float high=Mathf.Max(c.r,Mathf.Max(c.g,c.b)),low=Mathf.Min(c.r,Mathf.Min(c.g,c.b));
                if(style>0 && high-low<.13f && high>.34f)
                { c.r*=metal.r;c.g*=metal.g;c.b*=metal.b; }
                pixels[y*size+x]=c;
            }
            var texture=new Texture2D(size,size,TextureFormat.RGBA32,false)
                {name="Animated wheel "+key,filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
            texture.SetPixels(pixels);texture.Apply(false,true);
            var sprite=Sprite.Create(texture,new Rect(0,0,size,size),new Vector2(.5f,.5f),16);
            wheelCache.Add(key,sprite);return sprite;
        }
        public void Dispose()
        {
            foreach(var sprite in wheelCache.Values)
            { Object.Destroy(sprite.texture);Object.Destroy(sprite); }
            wheelCache.Clear();
        }
        public void Render(float halfWidth,double playerDistance,double rivalDistance,double playerRadius,double rivalRadius)
        {
            edge.localPosition=new Vector3(0,.62f,0);
            edge.localScale=new Vector3((halfWidth*2+2)/whiteSize.x,.045f/whiteSize.y,1);
            float span=halfWidth*2+8;
            for(int i=0;i<posts.Length;i++)
            {
                float x=Mathf.Repeat(i*span/posts.Length-(float)playerDistance*.28f,span)-span*.5f;
                posts[i].localPosition=new Vector3(Snap(x),.93f,0);
                posts[i].localScale=new Vector3(.17f/whiteSize.x,.55f/whiteSize.y,1);
            }
            Rotate(0,playerDistance,playerRadius);Rotate(2,rivalDistance,rivalRadius);
        }
        private void Rotate(int offset,double distance,double radius)
        {
            // Quantized rotation keeps spokes crisp; no wall-clock motion during pause.
            float angle=(float)(-(distance/(2*System.Math.PI*radius)*360)%360);
            var rotation=Quaternion.Euler(0,0,Mathf.Round(angle/22.5f)*22.5f);
            rims[offset].localRotation=rims[offset+1].localRotation=rotation;
        }
        private static float Snap(float x)=>Mathf.Round(x*32)/32;
    }
}
