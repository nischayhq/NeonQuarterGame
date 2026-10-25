using UnityEngine;
namespace NeonQuarter
{
    /// <summary>Bounded pixel smoke and exhaust pool. Presentation never changes grip or awards.</summary>
    public sealed class RaceEffects : MonoBehaviour
    {
        private const int Count=32;
        private readonly SpriteRenderer[] particles=new SpriteRenderer[Count];
        private readonly Vector3[] velocity=new Vector3[Count];
        private readonly float[] life=new float[Count];
        private readonly bool[] fire=new bool[Count];
        private RaceDirector race;
        private Transform car;
        private int cursor;
        private float nextSmoke,nextFlame,clock;
        private RaceState previous;
        private float unit;
        public void Configure(RaceDirector director,Transform body,Material material)
        {
            race=director;car=body;var sprite=Resources.Load<Sprite>("Art/white");unit=sprite.bounds.size.x;
            for(int i=0;i<Count;i++)
            {
                var go=new GameObject("Pooled exhaust "+i);go.transform.SetParent(transform,false);
                var renderer=go.AddComponent<SpriteRenderer>();renderer.sprite=sprite;renderer.sharedMaterial=material;
                renderer.sortingOrder=6;renderer.enabled=false;particles[i]=renderer;
            }
        }
        private void LateUpdate()
        {
            if(race==null||race.Paused)return;
            if(previous!=race.State&&race.State==RaceState.Ready)Clear();previous=race.State;
            float dt=Mathf.Min(Time.deltaTime,.05f);clock+=dt;
            bool smoke=race.BurnoutActive||(race.State==RaceState.Racing&&race.Player.Simulation.WheelSlip>.25&&race.Player.SpeedKph<65);
            if(smoke&&clock>=nextSmoke){Spawn(false);nextSmoke=clock+.055f;}
            if(race.State==RaceState.Racing&&race.Player.Simulation.NosActive&&clock>=nextFlame){Spawn(true);nextFlame=clock+.035f;}
            for(int i=0;i<Count;i++)
            {
                if(life[i]<=0)continue;
                life[i]-=dt;if(life[i]<=0){particles[i].enabled=false;continue;}
                particles[i].transform.position+=velocity[i]*dt;
                float size=fire[i]?.12f+life[i]*.45f:.14f+(1-life[i])*.52f;
                particles[i].transform.localScale=Vector3.one*(size/unit);
                particles[i].color=fire[i]?new Color(.35f,.75f,1,Mathf.Clamp01(life[i]*5)):new Color(.72f,.75f,.77f,Mathf.Clamp01(life[i])*.65f);
            }
        }
        private void Spawn(bool flame)
        {
            int i=cursor;cursor=(cursor+1)%Count;fire[i]=flame;life[i]=flame?.18f:1;
            particles[i].transform.position=car.position+new Vector3(flame?-3.7f:-2.1f,flame?-.35f:-.65f,0);
            velocity[i]=new Vector3(flame?-5:-1.2f,flame?.1f:.65f+(i%3)*.13f,0);
            particles[i].enabled=true;
        }
        private void Clear()
        {
            clock=nextSmoke=nextFlame=0;cursor=0;
            for(int i=0;i<Count;i++){life[i]=0;if(particles[i]!=null)particles[i].enabled=false;}
        }
        private void OnDisable(){Clear();}
    }
}
