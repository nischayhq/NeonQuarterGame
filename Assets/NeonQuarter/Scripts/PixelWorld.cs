using System;
using UnityEngine;
namespace NeonQuarter
{
    /// <summary>Side-on race presentation. Distances remain owned by the simulation.</summary>
    public sealed class PixelWorld : MonoBehaviour
    {
        private RaceDirector race;
        private GarageManager garage;
        private SpriteRenderer body, rivalBody, backdrop;
        private Material material;
        private Sprite[] cars;
        private CarArt art;
        private Transform finish;
        private TrackPresentation trackPresentation;
        private TrackSkyline skyline;
        private readonly Transform[] markers = new Transform[12];
        private float halfWidth;
        private readonly SpriteRenderer[] roadTiles = new SpriteRenderer[3];
        private Sprite roadSprite;
        public void Configure(RaceDirector director, GarageManager g, Material spriteMaterial)
        {
            race=director; garage=g; material=spriteMaterial;
            cars=new[]{Load("coupe"),Load("muscle"),Load("hatch")};art=new CarArt(cars);
            backdrop=Make("Sunset industrial strip",Load("sunset"),Vector3.zero,-20);
            // Split the asphalt out of the stationary scenery. Keep the original texture owned by Resources.
            var source=backdrop.sprite;
            var rect=source.rect;
            rect.height=Mathf.Round(rect.height*144f/384f);
            roadSprite=Sprite.Create(source.texture,rect,new Vector2(.5f,.5f),source.pixelsPerUnit,0,SpriteMeshType.FullRect);
            roadSprite.name="Scrolling asphalt";
            for(int i=0;i<roadTiles.Length;i++)
                roadTiles[i]=Make("Scrolling road "+i,roadSprite,Vector3.zero,-19);
            skyline=new TrackSkyline(transform,Load("white"),material);
            body=Make("Player car",cars[0],Vector3.zero,5);
            rivalBody=Make("Rival car",cars[1],Vector3.zero,3);
            rivalBody.sprite=art.Get(1,3,0,0,true);
            for(int i=0;i<markers.Length;i++)
            {
                var marker=Make("Lane marker",Load("white"),Vector3.zero,-3);
                marker.color=new Color(.8f,.78f,.67f,.65f);
                marker.transform.localScale=new Vector3(1.4f/marker.sprite.bounds.size.x,.045f/marker.sprite.bounds.size.y,1);
                markers[i]=marker.transform;
            }
            finish=Make("Finish flag",Load("finish"),Vector3.zero,0).transform;
            trackPresentation=new TrackPresentation(transform,material,Load("white"),body,rivalBody);
            RefreshGarage();
            gameObject.AddComponent<RaceEffects>().Configure(race,body.transform,material);
        }
        private static Sprite Load(string name)
        {
            var sprite=Resources.Load<Sprite>("Art/"+name);
            if(sprite==null) throw new InvalidOperationException("Sprite missing: Art/"+name+". Wait for Phase 1 art import repair, then press Play again.");
            return sprite;
        }
        private SpriteRenderer Make(string name,Sprite sprite,Vector3 position,int order)
        {
            var go=new GameObject(name);go.transform.SetParent(transform,false);go.transform.localPosition=position;
            var sr=go.AddComponent<SpriteRenderer>();sr.sprite=sprite;sr.sortingOrder=order;sr.sharedMaterial=material;return sr;
        }
        private static void Width(SpriteRenderer sr,float width) => sr.transform.localScale=Vector3.one*(width/sr.sprite.bounds.size.x);
        public void RefreshGarage()
        {
            if(body==null)return;
            var d=garage.Snapshot;var build=garage.CurrentBuild;
            body.sprite=art.Get(d.CarIndex,d.PaintIndex,build.WheelStyle,build.BodyKit,true);body.color=Color.white;
            Width(body,7.8f);Width(rivalBody,7.5f);
            trackPresentation?.SetCar(garage.Snapshot.CarIndex,garage.CurrentBuild.WheelStyle);
        }
        public Sprite SelectedSprite()
        {
            var d=garage.Snapshot;var build=garage.CurrentBuild;
            return art.Get(d.CarIndex,d.PaintIndex,build.WheelStyle,build.BodyKit);
        }
        private void OnDestroy(){trackPresentation?.Dispose();art?.Dispose();if(roadSprite!=null)Destroy(roadSprite);}
        private static float Snap(float x) => Mathf.Round(x*32)/32;
        private void RenderRoad(float viewportHalfWidth,double distance)
        {
            float width=viewportHalfWidth*2;
            if(width<=0)return;
            float height=8.3f*roadSprite.rect.height/backdrop.sprite.rect.height;
            double travel=distance*.28;
            double cycle=System.Math.Floor(travel/width);
            float phase=(float)(travel-cycle*width);
            for(int i=0;i<roadTiles.Length;i++)
            {
                var tile=roadTiles[i];
                // Mirrored neighbours share identical edge pixels, including at recycling.
                tile.flipX=(((long)cycle+i)&1)!=0;
                tile.transform.position=new Vector3((i-1)*width-phase,1.1f-8.3f*.5f+height*.5f,0);
                tile.transform.localScale=new Vector3(width/roadSprite.bounds.size.x,height/roadSprite.bounds.size.y,1);
            }
        }
        private void LateUpdate()
        {
            if(race==null)return;
            var camera=Camera.main;if(camera==null)return;
            halfWidth=camera.orthographicSize*camera.aspect;
            // Match the race viewport above the touch dashboard, including wide mobile displays.
            backdrop.transform.position=new Vector3(0,1.1f,0);
            backdrop.transform.localScale=new Vector3(halfWidth*2/backdrop.sprite.bounds.size.x,8.3f/backdrop.sprite.bounds.size.y,1);
            float distance=(float)race.Player.Simulation.DistanceM;
            RenderRoad(halfWidth,race.Player.Simulation.DistanceM);
            skyline.Render(halfWidth,race.Player.Simulation.DistanceM);
            float x=-halfWidth*.32f;
            body.transform.position=new Vector3(Snap(x),-1.8f,0);
            rivalBody.transform.position=new Vector3(Snap(x+(float)(race.Rival.Simulation.DistanceM-race.Player.Simulation.DistanceM)*.28f),-.35f,0);
            trackPresentation.Render(halfWidth,race.Player.Simulation.DistanceM,race.Rival.Simulation.DistanceM,
                race.Player.Simulation.Spec.WheelRadiusM,race.Rival.Simulation.Spec.WheelRadiusM,race.Paused);
            float span=halfWidth*2+8;
            for(int i=0;i<markers.Length;i++)
                markers[i].position=new Vector3(Snap(Mathf.Repeat(i*span/markers.Length-distance*.28f,span)-span*.5f),-1.08f,0);
            finish.position=new Vector3(Snap(x+(float)(RaceDirector.TrackMeters-distance)*.28f),-.7f,0);
        }
    }
}

