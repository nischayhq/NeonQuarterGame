using UnityEngine;
namespace NeonQuarter
{
    public sealed class RaceAudio : MonoBehaviour
    {
        private RaceDirector race;
        private GarageManager garage;
        private AudioSource engine, effect, music;
        private AudioClip shift, finish;
        private bool appPaused,focusLost;
        public void Configure(RaceDirector r, GarageManager g)
        {
            race = r; garage = g;
            music=gameObject.AddComponent<AudioSource>();music.clip=Resources.Load<AudioClip>("Audio/afterhours");
            music.loop=true;music.spatialBlend=0;music.volume=0;if(music.clip!=null)music.Play();
            engine = gameObject.AddComponent<AudioSource>(); effect = gameObject.AddComponent<AudioSource>();
            engine.clip = Resources.Load<AudioClip>("Audio/engine"); engine.loop = true; engine.spatialBlend = 0;
            shift = Resources.Load<AudioClip>("Audio/shift"); finish = Resources.Load<AudioClip>("Audio/finish");
            race.Player.Transmission.Shifted += OnShift; race.Completed += OnFinish;garage.Changed+=ApplyLevels;ApplyLevels();engine.Play();
        }
        public void PreviewEffects(){if(effect!=null&&shift!=null)effect.PlayOneShot(shift,.6f);}
        private void OnShift(bool perfect)
        {
            if(shift!=null)effect.PlayOneShot(shift, perfect ? .8f : .5f);
#if UNITY_ANDROID || UNITY_IOS
            if (perfect && garage.Haptics) Handheld.Vibrate();
#endif
        }
        private void OnFinish() { if(finish!=null)effect.PlayOneShot(finish, 1); }
        private void Update()
        {
            if (engine == null) return;
            music.volume=Mathf.MoveTowards(music.volume,garage.MusicVolume*(race.State==RaceState.Racing?.12f:.28f),Time.unscaledDeltaTime*.4f);
            engine.pitch = Mathf.Lerp(.65f, 2.7f, race.Player.Rpm / (float)race.Player.Simulation.Spec.RedlineRpm);
            engine.volume = race.Paused || race.State == RaceState.Finished ? 0 : garage.SfxVolume * .32f;
        }
        private void ApplyLevels()
        {
            if(music==null||engine==null||effect==null)return;
            bool silence=appPaused||focusLost||garage.Volume==0;
            music.mute=engine.mute=effect.mute=silence;
            music.volume=garage.MusicVolume*(race.State==RaceState.Racing?.12f:.28f);
            effect.volume=garage.SfxVolume;
            engine.volume=race.Paused||race.State==RaceState.Finished?0:garage.SfxVolume*.32f;
        }
        private void OnApplicationPause(bool value){appPaused=value;ApplyLevels();}
        private void OnApplicationFocus(bool value){focusLost=!value;ApplyLevels();}
        private void OnDestroy()
        {
            if (race == null) return;
            garage.Changed-=ApplyLevels;race.Player.Transmission.Shifted -= OnShift; race.Completed -= OnFinish;
        }
    }
}
