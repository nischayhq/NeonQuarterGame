using UnityEngine;
namespace NeonQuarter
{
    public sealed class RaceAudio : MonoBehaviour
    {
        private RaceDirector race;
        private GarageManager garage;
        private AudioSource engine, effect, music;
        private AudioClip shift, finish;
        public void Configure(RaceDirector r, GarageManager g)
        {
            race = r; garage = g;
            music=gameObject.AddComponent<AudioSource>();music.clip=Resources.Load<AudioClip>("Audio/afterhours");
            music.loop=true;music.spatialBlend=0;music.volume=0;if(music.clip!=null)music.Play();
            engine = gameObject.AddComponent<AudioSource>(); effect = gameObject.AddComponent<AudioSource>();
            engine.clip = Resources.Load<AudioClip>("Audio/engine"); engine.loop = true; engine.spatialBlend = 0;
            shift = Resources.Load<AudioClip>("Audio/shift"); finish = Resources.Load<AudioClip>("Audio/finish");
            race.Player.Transmission.Shifted += OnShift; race.Completed += OnFinish; engine.Play();
        }
        private void OnShift(bool perfect)
        {
            if(shift!=null)effect.PlayOneShot(shift, garage.Volume * (perfect ? .8f : .5f));
#if UNITY_ANDROID || UNITY_IOS
            if (perfect && garage.Haptics) Handheld.Vibrate();
#endif
        }
        private void OnFinish() { if(finish!=null)effect.PlayOneShot(finish, garage.Volume); }
        private void Update()
        {
            if (engine == null) return;
            music.volume=Mathf.MoveTowards(music.volume,garage.Volume*(race.State==RaceState.Racing?.12f:.28f),Time.unscaledDeltaTime*.4f);
            engine.pitch = Mathf.Lerp(.65f, 2.7f, race.Player.Rpm / (float)race.Player.Simulation.Spec.RedlineRpm);
            engine.volume = race.Paused || race.State == RaceState.Finished ? 0 : garage.Volume * .32f;
        }
        private void OnDestroy()
        {
            if (race == null) return;
            race.Player.Transmission.Shifted -= OnShift; race.Completed -= OnFinish;
        }
    }
}
