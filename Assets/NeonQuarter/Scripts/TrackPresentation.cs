using UnityEngine;
namespace NeonQuarter
{
    /// <summary>Bounded, presentation-only objects. Parent destruction owns cleanup.</summary>
    internal sealed class TrackPresentation
    {
        private readonly Transform[] posts=new Transform[16];
        private readonly Transform edge;
        private readonly Vector2 whiteSize;
        private readonly Transform[] rims=new Transform[4];
        private readonly SpriteRenderer[] rimRenderers=new SpriteRenderer[4];
        private readonly SpriteRenderer player,rival;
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
            // Authored texture coordinates measured from the top-left; overlay only the inner rim.
            PositionRims(player,0,car);
            PositionRims(rival,2,1);
            Color metal=wheelStyle==2?new Color(1f,.70f,.30f):Color.white;
            rimRenderers[0].color=rimRenderers[1].color=metal;
        }
        private void PositionRims(SpriteRenderer body,int offset,int car)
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
                var sprite=rimRenderers[offset+i].sprite;
                float size=bounds.size.x*12f/192f;
                rims[offset+i].localScale=new Vector3(size/sprite.bounds.size.x,size/sprite.bounds.size.y,1);
            }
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
