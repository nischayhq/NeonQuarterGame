using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem.OnScreen;
namespace NeonQuarter
{
    public sealed class GameHud : MonoBehaviour
    {
        private static readonly Color Ink=new Color(.035f,.055f,.08f,.97f);
        private static readonly Color Gold=new Color(1,.76f,.34f);
        private RaceDirector race;
        private GarageManager garage;
        private PixelWorld world;
        private Font font;
        private RectTransform root;
        private Text speed,gear,rpm,status,telemetry,credits,garageStats,carTitle,audioLabel;
        private readonly Text[] upgrades=new Text[3];
        private Image nosFill,distanceFill,garageCar;
        private readonly Image[] revLights=new Image[18];
        private int litRevs=-1;
        private Text garageCount;
        private GameObject garagePanel,controls,pausePanel,dashboard;
        private Button modeButton;
        private Text modeHelp;
        private Button start,garageButton,retry,eventButton;
        private bool inGarage;
        private GarageWorkbench workbench;
        private GarageArtwork artwork;
        private CockpitDial dial,speedDial;
        private GameInput liveInput;
        private readonly Image[] pedalTravel=new Image[3];
        private float nextRefresh;
        private Text drivingHint;
        private DrivingCue lastCue = DrivingCue.Hidden;
        private Sprite[] carSprites;
        public void Configure(RaceDirector r,GarageManager g,PixelWorld w)
        {
            artwork=new GarageArtwork();
            race=r;garage=g;world=w;liveInput=r.GetComponent<GameInput>();font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            carSprites=new[]{Resources.Load<Sprite>("Art/coupe"),Resources.Load<Sprite>("Art/muscle"),Resources.Load<Sprite>("Art/hatch")};
            var canvas=gameObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var scale=gameObject.AddComponent<CanvasScaler>();scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scale.referenceResolution=new Vector2(1280,720);scale.matchWidthOrHeight=.5f;
            gameObject.AddComponent<GraphicRaycaster>();
            root=Panel(transform,"Safe area",Color.clear,Vector2.zero,Vector2.one);root.gameObject.AddComponent<SafeArea>();
            var top=Panel(root,"Header",Ink,new Vector2(0,.90f),Vector2.one);
            Label(top,"NEON QUARTER",25,Gold,new Vector2(.025f,.18f),new Vector2(.28f,.85f));
            Label(top,"MIDNIGHT MOTOR CLUB",12,Color.gray,new Vector2(.28f,.18f),new Vector2(.49f,.85f));
            credits=Label(top,"",23,Gold,new Vector2(.56f,.15f),new Vector2(.76f,.85f));
            garageButton=Button(top,"WORKSHOP",new Vector2(.77f,.15f),new Vector2(.93f,.85f),()=>ToggleGarage(!inGarage));
            Button(top,"II",new Vector2(.945f,.15f),new Vector2(.99f,.85f),()=>{if(!inGarage)race.SetPaused(!race.Paused);});
            var dash=Panel(root,"Dashboard",Ink,Vector2.zero,new Vector2(1,.27f));dashboard=dash.gameObject;
            Panel(dash,"Dashboard top trim",new Color(.20f,.35f,.42f),new Vector2(0,.985f),Vector2.one);
            Transform rpmFace,speedFace;
            dial=Gauge(dash,"Tachometer",.28f,.47f,9,1,out rpmFace);
            speedDial=Gauge(dash,"Speedometer",.52f,.71f,8,40,out speedFace);speedDial.SetRedline(1);
            Label(rpmFace,"RPM x1000",12,Gold,new Vector2(.25f,.20f),new Vector2(.75f,.30f));
            Label(speedFace,"KM/H",12,Gold,new Vector2(.30f,.20f),new Vector2(.70f,.30f));
            speed=Label(speedFace,"000",26,Color.white,new Vector2(.30f,.30f),new Vector2(.70f,.44f));
            Label(dash,"GEAR",11,Gold,new Vector2(.47f,.68f),new Vector2(.52f,.79f));
            gear=Label(dash,"1",40,Gold,new Vector2(.472f,.30f),new Vector2(.518f,.66f));
            rpm=Label(dash,"",13,Gold,new Vector2(.29f,.005f),new Vector2(.71f,.10f));
            for(int i=0;i<revLights.Length;i++)
            {
                float x=.31f+i*.020f;
                revLights[i]=Panel(dash,"Rev light "+i,new Color(.12f,.17f,.21f),new Vector2(x,.96f),new Vector2(x+.015f,.985f)).GetComponent<Image>();
            }
            nosFill=Bar(dash,"NOS reserve",new Vector2(.785f,.87f),new Vector2(.855f,.92f),new Color(.3f,.8f,1));
            distanceFill=Bar(root,"Track progress",new Vector2(0,.895f),new Vector2(1,.90f),Gold);
            status=Label(root,"",22,Color.white,new Vector2(.16f,.81f),new Vector2(.84f,.88f));
            telemetry=Label(root,"",15,Color.white,new Vector2(.22f,.76f),new Vector2(.78f,.81f));
            start=Button(root,"STAGE  /  402 M",new Vector2(.77f,.69f),new Vector2(.98f,.77f),()=>race.StartRace());
            eventButton=Button(root,"EVENT: QUICK RACE",new Vector2(.77f,.59f),new Vector2(.98f,.67f),()=>race.ToggleEvent());
            modeButton=Button(root,"MODE: EXPERT",new Vector2(.77f,.49f),new Vector2(.98f,.57f),()=>race.CycleDrivingMode());
            modeHelp=Label(root,"",13,Gold,new Vector2(.02f,.28f),new Vector2(.98f,.34f));
            retry=Button(root,"RACE AGAIN",new Vector2(.77f,.69f),new Vector2(.98f,.77f),()=>{race.ResetRace();world.RefreshGarage();});
            controls=Panel(dash,"Touch pedals",Color.clear,Vector2.zero,Vector2.one).gameObject;
            Pedal(controls.transform,"CLUTCH",new Vector2(.02f,.12f),new Vector2(.105f,.74f),"<Gamepad>/leftTrigger");
            Pedal(controls.transform,"BRAKE",new Vector2(.12f,.12f),new Vector2(.205f,.74f),"<Gamepad>/leftStick/y");
            Pedal(controls.transform,"-",new Vector2(.22f,.32f),new Vector2(.275f,.82f),"<Gamepad>/buttonWest");
            Pedal(controls.transform,"+",new Vector2(.715f,.32f),new Vector2(.77f,.82f),"<Gamepad>/buttonNorth");
            Pedal(controls.transform,"NOS",new Vector2(.78f,.16f),new Vector2(.86f,.81f),"<Gamepad>/buttonSouth");
            Pedal(controls.transform,"GAS",new Vector2(.885f,.08f),new Vector2(.98f,.93f),"<Gamepad>/rightTrigger");
            drivingHint=Label(root,"",16,Gold,new Vector2(.24f,.69f),new Vector2(.73f,.75f));
            drivingHint.gameObject.name="Driving guidance";
            race.ControlsReset+=ResetTouchControls;
            BuildGarage();
            workbench=gameObject.AddComponent<GarageWorkbench>();workbench.Configure(root,garage,()=>{ApplyCar();RefreshGarage();},artwork);
            pausePanel=Panel(root,"Pause",Ink,new Vector2(.3f,.38f),new Vector2(.7f,.68f)).gameObject;
            Label(pausePanel.transform,"RACE PAUSED",28,Gold,new Vector2(.1f,.55f),new Vector2(.9f,.9f));
            Button(pausePanel.transform,"RESUME",new Vector2(.2f,.12f),new Vector2(.8f,.45f),()=>race.SetPaused(false));
            gameObject.AddComponent<RaceOverlay>().Configure(root,race,()=>inGarage,()=>{race.NextRace();world.RefreshGarage();},()=>ToggleGarage(true),artwork);
            pausePanel.SetActive(false);garage.Changed+=RefreshGarage;RefreshGarage();ToggleGarage(true);
        }
        private CockpitDial Gauge(Transform parent,string name,float left,float right,int divisions,int step,out Transform face)
        {
            var slot=Panel(parent,name+" slot",Color.clear,new Vector2(left,.10f),new Vector2(right,.94f));
            var square=Panel(slot,name,Color.clear,Vector2.zero,Vector2.one);
            var fit=square.gameObject.AddComponent<AspectRatioFitter>();fit.aspectMode=AspectRatioFitter.AspectMode.FitInParent;fit.aspectRatio=1;
            var gauge=square.gameObject.AddComponent<CockpitDial>();gauge.raycastTarget=false;face=square;
            for(int i=0;i<=divisions;i++)
            {
                float angle=(210f-240f*i/divisions)*Mathf.Deg2Rad;
                Vector2 center=new Vector2(.5f+Mathf.Cos(angle)*.285f,.5f+Mathf.Sin(angle)*.285f);
                Label(square,(i*step).ToString(),12,new Color(.81f,.86f,.91f),center-new Vector2(.065f,.045f),center+new Vector2(.065f,.045f));
            }
            return gauge;
        }
        private void BuildGarage()
        {
            garagePanel=Panel(root,"Workshop",Ink,Vector2.zero,new Vector2(1,.895f)).gameObject;
            Art(garagePanel.transform,"Workshop art","workshop",new Vector2(0,.20f),Vector2.one,false);
            var banner=Panel(garagePanel.transform,"Garage heading",new Color(.025f,.04f,.065f,.94f),new Vector2(0,.87f),Vector2.one);
            garageCount=Label(banner,"",13,Gold,new Vector2(.025f,.1f),new Vector2(.28f,.9f));
            Label(banner,"BUILD  /  TUNE  /  RACE",15,Color.white,new Vector2(.57f,.1f),new Vector2(.97f,.9f));
            var info=Panel(garagePanel.transform,"Vehicle information",new Color(.025f,.04f,.065f,.94f),new Vector2(.025f,.36f),new Vector2(.285f,.83f));
            Panel(info,"Accent",Gold,new Vector2(0,.96f),Vector2.one);
            Label(info,"SELECTED MACHINE",12,Gold,new Vector2(.06f,.83f),new Vector2(.94f,.94f));
            carTitle=Label(info,"",28,Color.white,new Vector2(.06f,.65f),new Vector2(.94f,.84f));
            garageStats=Label(info,"",17,new Color(.78f,.85f,.89f),new Vector2(.06f,.22f),new Vector2(.94f,.65f));
            Button(info,"SHOP + TUNING",new Vector2(.06f,.045f),new Vector2(.94f,.19f),()=>workbench.Open(0));
            // Layered rectangular shadows keep the presentation crisp without new textures.
            Panel(garagePanel.transform,"Vehicle shadow",new Color(0,0,0,.38f),new Vector2(.36f,.35f),new Vector2(.91f,.39f));
            Panel(garagePanel.transform,"Display line",new Color(.3f,.8f,.75f,.55f),new Vector2(.34f,.345f),new Vector2(.93f,.349f));
            garageCar=Art(garagePanel.transform,"Selected car","coupe",new Vector2(.31f,.36f),new Vector2(.97f,.74f),true);
            Button(garagePanel.transform,"NEXT CAR",new Vector2(.33f,.23f),new Vector2(.47f,.32f),()=>{garage.CycleCar();ApplyCar();});
            Button(garagePanel.transform,"PAINT",new Vector2(.49f,.23f),new Vector2(.62f,.32f),()=>garage.CyclePaint());
            var raceButton=Button(garagePanel.transform,"TO THE STRIP >",new Vector2(.70f,.23f),new Vector2(.97f,.32f),()=>ToggleGarage(false));
            raceButton.GetComponent<Image>().color=Gold;
            raceButton.GetComponentInChildren<Text>().color=new Color(.04f,.06f,.08f);
            var footer=Panel(garagePanel.transform,"Parts counter",Ink,Vector2.zero,new Vector2(1,.20f));
            Panel(footer,"Divider",new Color(.22f,.32f,.37f),new Vector2(0,.98f),Vector2.one);
            for(int i=0;i<3;i++)
            {
                float x=.02f+i*.23f;
                var b=Button(footer,"",new Vector2(x,.13f),new Vector2(x+.21f,.87f),()=>workbench.Open(3));
                artwork.Icon(b.transform,i,new Vector2(.015f,.06f),new Vector2(.35f,.94f));
                upgrades[i]=b.GetComponentInChildren<Text>();
                upgrades[i].rectTransform.anchorMin=new Vector2(.36f,.12f);
                upgrades[i].rectTransform.anchorMax=new Vector2(.98f,.9f);
                upgrades[i].alignment=TextAnchor.MiddleLeft;
            }
            audioLabel=Button(footer,"AUDIO",new Vector2(.72f,.52f),new Vector2(.98f,.87f),()=>workbench.Open(4)).GetComponentInChildren<Text>();
            Button(footer,"HAPTICS",new Vector2(.72f,.13f),new Vector2(.98f,.46f),()=>garage.SetHaptics(!garage.Snapshot.Haptics));
        }
        private Image Art(Transform parent,string name,string resource,Vector2 min,Vector2 max,bool preserve)
        {
            var rt=Panel(parent,name,Color.clear,min,max);var image=rt.gameObject.AddComponent<Image>();
            image.sprite=Resources.Load<Sprite>("Art/"+resource);image.preserveAspect=preserve;image.raycastTarget=false;return image;
        }
        private void ApplyCar(){race.ResetRace();if(inGarage)race.SetPaused(true);world.RefreshGarage();}
        private void ToggleGarage(bool value)
        {
            if(value && race.State!=RaceState.Ready && race.State!=RaceState.Finished)return;
            if(workbench!=null)workbench.Close();
            inGarage=value;garagePanel.SetActive(value);dashboard.SetActive(!value);world.gameObject.SetActive(!value);
            race.SetPaused(value);if(!value)ApplyCar();
            garageButton.GetComponentInChildren<Text>().text=value?"RACE >":"WORKSHOP";
        }
        private void RefreshGarage()
        {
            if(credits==null)return;
            var d=garage.Snapshot;credits.text=d.Credits.ToString("N0")+" CR";
            int owned=0;for(int i=0;i<3;i++)if((d.OwnedCars&(1<<i))!=0)owned++;
            garageCount.text="YOUR GARAGE  /  "+owned+" OWNED";
            var spec=garage.BuildSpec();carTitle.text=new[]{"KITE GT","IRON V8","SPARROW RS"}[d.CarIndex];
            garageStats.text=$"{spec.PeakTorqueNm:0} NM TORQUE\n{spec.MassKg:0} KG  /  RWD\nBEST  {(d.BestSeconds>0?d.BestSeconds.ToString("0.000")+"s":"--")}\n{d.Wins} WINS  /  {d.Races} RUNS\nHAPTICS {(d.Haptics?"ON":"OFF")}";
            garageCar.sprite=world.SelectedSprite();garageCar.color=Color.white;
            audioLabel.text=d.Volume>0?"AUDIO SETTINGS":"AUDIO SETTINGS / MUTED";
            for(int i=0;i<3;i++)
            {
                var part=(UpgradePart)i;int level=garage.Level(part);
                upgrades[i].text=part.ToString().ToUpperInvariant()+$"   {level}/5\n"+(level==5?"FULLY UPGRADED":garage.Cost(part)+" CR  /  VIEW PART");
            }
            world.RefreshGarage();
        }
        private void Update()
        {
            if(race==null)return;
            if(inGarage && !race.Paused)race.SetPaused(true);
            pausePanel.SetActive(race.Paused&&!inGarage);
            modeButton.gameObject.SetActive(!inGarage&&!race.Paused&&race.State==RaceState.Ready);
            modeButton.GetComponentInChildren<Text>().text="MODE: "+race.Mode.ToString().ToUpperInvariant();
            modeHelp.text=inGarage?"":race.ControlInstructions+" / SLIDE PEDALS DOWN TO RELEASE";
            controls.SetActive(!race.Paused&&!inGarage&&race.State!=RaceState.Finished);
            start.gameObject.SetActive(!inGarage&&!race.Paused&&race.State==RaceState.Ready);
            retry.gameObject.SetActive(false);
            eventButton.gameObject.SetActive(!inGarage&&!race.Paused&&race.State==RaceState.Ready);
            eventButton.GetComponentInChildren<Text>().text=race.IsPractice?"EVENT: PRACTICE":race.InTournament?"EVENT: NIGHT CUP":"EVENT: QUICK RACE";
            garageButton.interactable=race.State==RaceState.Ready||race.State==RaceState.Finished;
            if(Time.unscaledTime<nextRefresh)return;nextRefresh=Time.unscaledTime+.05f;
            var sim=race.Player.Simulation;
            dial.SetRpm((float)(sim.Rpm/9000.0));dial.SetRedline((float)(sim.Spec.RedlineRpm/9000.0));
            speedDial.SetRpm((float)(race.Player.SpeedKph/320.0));
            if(liveInput!=null){pedalTravel[0].fillAmount=liveInput.Clutch;pedalTravel[1].fillAmount=liveInput.Brake;pedalTravel[2].fillAmount=liveInput.Throttle;}
            var transmission=race.Player.Transmission;
            var cue=DrivingCoach.Evaluate(race.State,race.Paused,inGarage,sim.Rpm,sim.Spec.RedlineRpm,
                transmission.Gear,sim.Spec.Ratios.Length,transmission.IsShifting);
            if(cue!=lastCue)
            {
                lastCue=cue;drivingHint.text=DrivingCoach.Message(cue);
                drivingHint.color=cue==DrivingCue.LaunchReady||cue==DrivingCue.ShiftNow
                    ?new Color(.35f,1f,.6f):cue==DrivingCue.LowerLaunchRpm||cue==DrivingCue.ShiftLate
                    ?new Color(1f,.4f,.3f):Gold;
            }
            drivingHint.text=transmission.Gear==0?"NEUTRAL / SHIFT UP TO ENGAGE":race.Mode==DrivingMode.Expert?DrivingCoach.Message(cue):"AUTO CLUTCH / "+(race.Mode==DrivingMode.Beginner?"AUTO SHIFT":"TAP +/- TO SHIFT");
            speed.text=race.Player.SpeedKph.ToString("000");gear.text=transmission.Gear==0?"N":transmission.Gear.ToString();
            rpm.text=$"{sim.Rpm:0} RPM   /   NOS {sim.NosRemaining:0.0}s / TIRES {sim.TireTemperature:0}C";
            int count=Mathf.Clamp(Mathf.FloorToInt((float)(sim.Rpm/sim.Spec.RedlineRpm)*revLights.Length),0,revLights.Length);
            if(count!=litRevs)
            {
                litRevs=count;
                for(int i=0;i<revLights.Length;i++)
                    revLights[i].color=i>=count?new Color(.12f,.17f,.21f):
                        i<12?new Color(.25f,.85f,.65f):i<16?Gold:new Color(1f,.3f,.25f);
            }
            nosFill.fillAmount=(float)(sim.NosRemaining/sim.Spec.NosSeconds);
            distanceFill.fillAmount=(float)(sim.DistanceM/RaceDirector.TrackMeters);
            status.text=inGarage?"":race.State==RaceState.Countdown?Mathf.CeilToInt(Mathf.Max(0,race.Countdown)).ToString():race.State==RaceState.Racing?(race.Elapsed<.8?"GO!":sim.PerfectLaunch&&race.Elapsed<2?"PERFECT LAUNCH":race.IsPractice?"PRACTICE / 402 M":"QUARTER MILE  /  STREET DUEL"):race.Result;
            telemetry.text=inGarage?"":$"{race.Elapsed:0.000}s   /   {Mathf.Min(402.336f,(float)sim.DistanceM):0} M   /   RIVAL {race.Rival.Simulation.DistanceM-sim.DistanceM:+0.0;-0.0;0.0} M";
            if(!inGarage && race.State==RaceState.Finished&&race.PlayerTime>0)telemetry.text=$"YOU {race.PlayerTime:0.000}s   /   RIVAL {race.RivalTime:0.000}s";
            if(!string.IsNullOrEmpty(garage.LastError)){status.text="SAVE FAILED - FREE STORAGE AND RETRY";status.transform.SetAsLastSibling();}
        }
        private RectTransform Panel(Transform parent,string name,Color color,Vector2 min,Vector2 max)
        {
            var go=new GameObject(name,typeof(RectTransform));go.transform.SetParent(parent,false);
            var rt=(RectTransform)go.transform;rt.anchorMin=min;rt.anchorMax=max;rt.offsetMin=rt.offsetMax=Vector2.zero;
            if(color.a>0){var image=go.AddComponent<Image>();image.color=color;image.raycastTarget=false;}return rt;
        }
        private Text Label(Transform parent,string value,int size,Color color,Vector2 min,Vector2 max)
        {
            var rt=Panel(parent,value,Color.clear,min,max);var label=rt.gameObject.AddComponent<Text>();
            label.font=font;label.text=value;label.fontSize=size;label.color=color;label.alignment=TextAnchor.MiddleCenter;
            label.raycastTarget=false;label.resizeTextForBestFit=true;label.resizeTextMinSize=10;label.resizeTextMaxSize=size;return label;
        }
        private Button Button(Transform parent,string value,Vector2 min,Vector2 max,Action click)
        {
            var rt=Panel(parent,value,new Color(.10f,.16f,.21f),min,max);rt.GetComponent<Image>().raycastTarget=true;
            artwork.Style(rt.GetComponent<Image>());
            Panel(rt,"Button highlight",new Color(.35f,.57f,.64f,.5f),new Vector2(.04f,.97f),new Vector2(.96f,.985f));
            var button=rt.gameObject.AddComponent<Button>();var colors=button.colors;colors.highlightedColor=new Color(1,.85f,.6f);colors.pressedColor=Gold;button.colors=colors;
            var nav=button.navigation;nav.mode=Navigation.Mode.None;button.navigation=nav;
            Label(rt,value,18,Color.white,new Vector2(.03f,.06f),new Vector2(.97f,.94f));
            if(click!=null)button.onClick.AddListener(()=>click());return button;
        }
        private void Pedal(Transform parent,string value,Vector2 min,Vector2 max,string path)
        {
            var b=Button(parent,value,min,max,null);
            var caption=b.GetComponentInChildren<Text>();
            caption.text=value=="+"?"SHIFT UP":value=="-"?"SHIFT DOWN":value;
            caption.fontSize=12;caption.resizeTextMaxSize=12;
            caption.rectTransform.anchorMin=new Vector2(.05f,.035f);caption.rectTransform.anchorMax=new Vector2(.95f,.23f);
            if(value=="NOS")artwork.Icon(b.transform,2,new Vector2(.18f,.25f),new Vector2(.82f,.93f));
            else
            {
                var glyph=Panel(b.transform,"Control symbol",Color.clear,new Vector2(.18f,.28f),new Vector2(.82f,.90f));
                glyph.gameObject.AddComponent<ControlGlyph>().Configure(value);
            }
            if(value=="GAS")b.GetComponent<Image>().color=new Color(.22f,.18f,.11f);
            if(value=="GAS"||value=="CLUTCH"||value=="BRAKE")b.gameObject.AddComponent<AnalogPedal>().controlPath=path;
            else b.gameObject.AddComponent<OnScreenButton>().controlPath=path;
            int pedal=value=="CLUTCH"?0:value=="BRAKE"?1:value=="GAS"?2:-1;
            if(pedal>=0)
            {
                pedalTravel[pedal]=Bar(b.transform,"Pedal travel",new Vector2(.91f,.26f),new Vector2(.96f,.90f),Gold);
                pedalTravel[pedal].fillMethod=Image.FillMethod.Vertical;pedalTravel[pedal].fillAmount=0;
            }
        }
        private Image Bar(Transform parent,string name,Vector2 min,Vector2 max,Color color)
        {
            var rt=Panel(parent,name,new Color(.15f,.18f,.22f),min,max);
            var fill=Panel(rt,"Fill",color,Vector2.zero,Vector2.one).GetComponent<Image>();
            fill.sprite=Resources.Load<Sprite>("Art/white");fill.type=Image.Type.Filled;fill.fillMethod=Image.FillMethod.Horizontal;return fill;
        }
        private void ResetTouchControls()
        {
            if(controls==null)return;
            controls.SetActive(false);
            controls.SetActive(!race.Paused&&!inGarage&&race.State!=RaceState.Finished);
        }
        private void OnDestroy(){if(race!=null)race.ControlsReset-=ResetTouchControls;if(garage!=null)garage.Changed-=RefreshGarage;artwork?.Dispose();}
    }
}


