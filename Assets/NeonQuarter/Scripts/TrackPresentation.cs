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
        private readonly WheelArtwork artwork=new WheelArtwork();
        private readonly Transform[] tyres=new Transform[4];
        private readonly double[] previous=new double[2],current=new double[2],sampleTime={-1,-1};
        public TrackPresentation(Transform parent,Material material,Sprite white,SpriteRenderer player,SpriteRenderer rival)
        {
            this.player=player;this.rival=rival;whiteSize=white.bounds.size;
            edge=Create(parent,"Far lane edge",white,material,-4,new Color(.65f,.75f,.75f,.65f));
            for(int i=0;i<posts.Length;i++)
                posts[i]=Create(parent,"Barrier post "+i,white,material,-5,
                    i%2==0?new Color(.88f,.65f,.29f):new Color(.18f,.27f,.32f));
            for(int i=0;i<4;i++)
            {
                var body=i<2?player:rival;
                tyres[i]=Create(body.transform,"Circular tyre "+i,artwork.Tyre,material,body.sortingOrder+1,Color.white);
                rims[i]=Create(body.transform,"Animated rim "+i,artwork.Rim(0),material,body.sortingOrder+2,Color.white);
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
            PositionRims(player,0,car,wheelStyle);
            PositionRims(rival,2,1,0);
        }
        private void PositionRims(SpriteRenderer body,int offset,int car,int style)
        {
            var bounds=body.sprite.bounds;
            int height=(int)body.sprite.rect.height;
            for(int i=0;i<2;i++)
            {
                Vector2 center=WheelArtwork.Center(car,i,height);
                Vector3 position=new Vector3(bounds.min.x+center.x/body.sprite.pixelsPerUnit,
                    bounds.min.y+center.y/body.sprite.pixelsPerUnit,0);
                rims[offset+i].localPosition=tyres[offset+i].localPosition=position;
                var sprite=artwork.Rim(style);
                rimRenderers[offset+i].sprite=sprite;
                float diameter=WheelArtwork.Diameter/body.sprite.pixelsPerUnit;
                rims[offset+i].localScale=tyres[offset+i].localScale=Vector3.one*(diameter/sprite.bounds.size.x);
            }
        }
        public void Dispose(){artwork.Dispose();}
        public void Render(float halfWidth,double playerDistance,double rivalDistance,double playerRadius,double rivalRadius,bool paused)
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
            Rotate(0,playerDistance,playerRadius,paused);Rotate(2,rivalDistance,rivalRadius,paused);
        }
        private void Rotate(int offset,double distance,double radius,bool paused)
        {
            int index=offset/2;
            bool reset=distance<current[index];
            if(reset)previous[index]=current[index]=distance;
            else if(sampleTime[index]!=Time.fixedTimeAsDouble){previous[index]=current[index];current[index]=distance;}
            sampleTime[index]=Time.fixedTimeAsDouble;
            if(paused&&!reset)return;
            // Interpolate between physics samples; no angular snapping or frame-rate speed cap.
            float alpha=Mathf.Clamp01((Time.time-Time.fixedTime)/Time.fixedDeltaTime);
            double visual=previous[index]+(current[index]-previous[index])*alpha;
            float angle=(float)(-(visual/(2*System.Math.PI*System.Math.Max(.01,radius))*360)%360);
            rims[offset].localRotation=rims[offset+1].localRotation=Quaternion.Euler(0,0,angle);
        }
        private static float Snap(float x)=>Mathf.Round(x*32)/32;
    }
}

