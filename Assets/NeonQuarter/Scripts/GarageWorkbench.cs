using System;
using UnityEngine;
using UnityEngine.UI;
namespace NeonQuarter
{
    /// <summary>Garage-only dealership, tune draft and analytical dyno. Purchases go through GarageManager.</summary>
    public sealed class GarageWorkbench : MonoBehaviour
    {
        private GarageManager garage;
        private Font font;
        private RectTransform panel,content;
        private Text message;
        private int page,preview;
        private double finalDrive;
        private double[] ratios;
        private readonly Text[] ratioLabels=new Text[7];
        private Action changed;
        public void Configure(Transform parent,GarageManager manager,Action onChanged)
        {
            garage=manager;changed=onChanged;font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            panel=Box(parent,"Workbench",new Vector2(.025f,.22f),new Vector2(.975f,.88f),new Color(.045f,.06f,.085f,.99f));
            panel.GetComponent<Image>().raycastTarget=true;
            Btn(panel,"DEALERSHIP",.02f,.87f,.19f,.97f,()=>Open(0));
            Btn(panel,"GEAR TUNING",.20f,.87f,.38f,.97f,()=>Open(1));
            Btn(panel,"DYNO",.39f,.87f,.50f,.97f,()=>Open(2));
            Btn(panel,"PARTS",.51f,.87f,.65f,.97f,()=>Open(3));
            Btn(panel,"AUDIO",.68f,.87f,.81f,.97f,()=>Open(4));
            Btn(panel,"CLOSE",.84f,.87f,.98f,.97f,Close);
            message=Label(panel,"",.03f,.01f,.97f,.10f,16);
            content=Box(panel,"Content",new Vector2(.02f,.12f),new Vector2(.98f,.84f),Color.clear);
            panel.gameObject.SetActive(false);
        }
        public void Close(){panel.gameObject.SetActive(false);}
        public void Open(int selected)
        {
            page=selected;panel.gameObject.SetActive(true);panel.SetAsLastSibling();
            foreach(Transform child in content){child.gameObject.SetActive(false);Destroy(child.gameObject);}
            message.text="";
            if(page==0)Dealer();else if(page==1)Tune();else if(page==2)Dyno();else if(page==3)Parts();else AudioSettings();
        }
        private void Dealer()
        {
            Label(content,GarageManager.CarNames[preview],.30f,.78f,.70f,.98f,27);
            var art=Box(content,"Car preview",new Vector2(.23f,.30f),new Vector2(.77f,.76f),Color.clear).gameObject.AddComponent<Image>();
            art.sprite=Resources.Load<Sprite>("Art/"+new[]{"coupe","muscle","hatch"}[preview]);art.preserveAspect=true;art.raycastTarget=false;
            Label(content,garage.OwnsCar(preview)?"OWNED":"PRICE  "+GarageManager.CarPrice(preview).ToString("N0")+" CR",.25f,.17f,.75f,.29f,20);
            Btn(content,"<",.03f,.38f,.15f,.65f,()=>{preview=(preview+2)%3;Open(0);});
            Btn(content,">",.85f,.38f,.97f,.65f,()=>{preview=(preview+1)%3;Open(0);});
            var buy=Btn(content,garage.OwnsCar(preview)?"SELECT CAR":"BUY & SELECT",.30f,0,.70f,.15f,()=>
            {
                bool ok=garage.OwnsCar(preview)?garage.SelectCar(preview):garage.BuyCar(preview);
                if(ok){changed?.Invoke();Open(0);message.text="CAR SELECTED";}
                else message.text=garage.LastError??"NOT ENOUGH CREDITS";
            });
            buy.interactable=garage.OwnsCar(preview)||garage.Snapshot.Credits>=GarageManager.CarPrice(preview);
            message.text="Purchased cars stay owned. Existing Phase 1 profiles retain all three cars.";
        }
        private void Tune()
        {
            var saved=garage.Snapshot;ratios=(double[])saved.GearRatios.Clone();finalDrive=saved.FinalDrive;
            for(int i=0;i<7;i++)
            {
                int index=i;float x=i<4?.02f:.52f;float y=.78f-(i<4?i:i-4)*.20f;
                Label(content,i==6?"FINAL DRIVE":"GEAR "+(i+1),x,y,x+.19f,y+.15f,17);
                Btn(content,"-",x+.20f,y,x+.27f,y+.15f,()=>Adjust(index,-.05));
                ratioLabels[i]=Label(content,"",x+.28f,y,x+.38f,y+.15f,20);
                Btn(content,"+",x+.39f,y,x+.46f,y+.15f,()=>Adjust(index,.05));
            }
            RefreshRatios();
            Btn(content,"RESET DRAFT",.53f,0,.74f,.15f,()=>{ratios=new VehicleSpec().Ratios;finalDrive=4.1;RefreshRatios();message.text="Defaults loaded into draft. Press APPLY to save.";});
            Btn(content,"APPLY",.77f,0,.98f,.15f,()=>
            {
                if(garage.SetTune(finalDrive,ratios)){changed?.Invoke();message.text="TUNE SAVED - applies to your next race";}
                else message.text=garage.LastError??"INVALID TUNE: gears must descend 1 > 2 > 3 > 4 > 5 > 6";
            });
            message.text="Draft changes save only with APPLY. Tune is saved for this car only.";
        }
        private void Parts()
        {
            var build=garage.CurrentBuild;var snapshot=garage.Snapshot;
            Label(content,GarageManager.CarNames[snapshot.CarIndex]+" / INDIVIDUAL BUILD",.03f,.88f,.97f,1,22);
            for(int i=0;i<3;i++)
            {
                int index=i;float x=.02f+i*.325f;var part=(UpgradePart)i;
                int level=garage.Level(part),cost=garage.Cost(part);
                var upgrade=Btn(content,part.ToString().ToUpperInvariant()+" "+level+"/5\n"+(level==5?"MAX":cost+" CR / UPGRADE"),x,.62f,x+.30f,.84f,()=>
                {
                    bool ok=garage.Buy(part);if(ok)changed?.Invoke();Open(3);message.text=ok?"UPGRADE SAVED FOR THIS CAR":garage.LastError??"PURCHASE REJECTED";
                });upgrade.interactable=level<5&&snapshot.Credits>=cost;
                bool wheelOwned=(build.OwnedWheels&(1<<i))!=0,kitOwned=(build.OwnedKits&(1<<i))!=0;
                string wheelName=new[]{"STOCK WHEELS","SILVER FINISH","BRONZE FINISH"}[i];
                string kitName=new[]{"STOCK BODY","STREET SKIRT","TRACK TRIM"}[i];
                var wheel=Btn(content,wheelName+"\n"+(build.WheelStyle==i?"EQUIPPED":wheelOwned?"EQUIP":GarageManager.CosmeticPrice(true,i)+" CR / BUY"),x,.32f,x+.30f,.54f,()=>Cosmetic(true,index));
                wheel.interactable=build.WheelStyle!=i&&(wheelOwned||snapshot.Credits>=GarageManager.CosmeticPrice(true,i));
                var kit=Btn(content,kitName+"\n"+(build.BodyKit==i?"EQUIPPED":kitOwned?"EQUIP":GarageManager.CosmeticPrice(false,i)+" CR / BUY"),x,.02f,x+.30f,.24f,()=>Cosmetic(false,index));
                kit.interactable=build.BodyKit!=i&&(kitOwned||snapshot.Credits>=GarageManager.CosmeticPrice(false,i));
            }
            message.text="Parts belong to this car. Owned cosmetics can be re-equipped free. Cosmetics do not change performance.";
        }
        private void Cosmetic(bool wheels,int index)
        {
            bool ok=garage.EquipCosmetic(wheels,index);if(ok)changed?.Invoke();Open(3);
            message.text=ok?"EQUIPPED AND SAVED FOR THIS CAR":garage.LastError??"NOT ENOUGH CREDITS";
        }
        private void AudioSettings()
        {
            var d=garage.Snapshot;
            Label(content,"AUDIO SETTINGS",.05f,.78f,.95f,.98f,26);
            Label(content,"MUSIC  "+Mathf.RoundToInt(d.MusicLevel*100)+"%",.10f,.52f,.48f,.72f,23);
            Label(content,"ENGINE / SFX  "+Mathf.RoundToInt(d.SfxLevel*100)+"%",.52f,.52f,.90f,.72f,23);
            Btn(content,"-",.13f,.31f,.27f,.49f,()=>ChangeAudio(true,-.1f));
            Btn(content,"+",.30f,.31f,.44f,.49f,()=>ChangeAudio(true,.1f));
            Btn(content,"-",.56f,.31f,.70f,.49f,()=>ChangeAudio(false,-.1f));
            Btn(content,"+",.73f,.31f,.87f,.49f,()=>ChangeAudio(false,.1f));
            Btn(content,d.Volume>0?"MUTE ALL":"UNMUTE",.08f,.04f,.48f,.23f,()=>
            {bool ok=garage.SetAudio(garage.Volume>0);Open(4);if(!ok)message.text=garage.LastError??"SETTING NOT SAVED";});
            Btn(content,"TEST SFX",.52f,.04f,.92f,.23f,()=>GetComponentInParent<RaceAudio>()?.PreviewEffects());
            message.text="Levels save immediately. Master mute preserves them. Music lowers during racing.";
        }
        private void ChangeAudio(bool music,float delta)
        {
            var d=garage.Snapshot;
            float value=Mathf.Clamp01(Mathf.Round(((music?d.MusicLevel:d.SfxLevel)+delta)*10)/10);
            bool ok=garage.SetAudioLevels(music?value:d.MusicLevel,music?d.SfxLevel:value);
            Open(4);if(!ok)message.text=garage.LastError??"SETTING NOT SAVED";
        }
        private void Adjust(int i,double amount)
        {
            if(i==6)finalDrive=Math.Round(Math.Max(2,Math.Min(6,finalDrive+amount)),2);
            else ratios[i]=Math.Round(Math.Max(.5,Math.Min(4.5,ratios[i]+amount)),2);
            RefreshRatios();
        }
        private void RefreshRatios(){for(int i=0;i<7;i++)ratioLabels[i].text=(i==6?finalDrive:ratios[i]).ToString("0.00");}
        private void Dyno()
        {
            var spec=garage.BuildSpec();var sim=new DragSimulation(spec);
            double peakHp=0,peakTorque=0;
            for(int i=0;i<=100;i++)
            {
                double rpm=spec.IdleRpm+(spec.RedlineRpm-spec.IdleRpm)*i/100;
                double tq=sim.TorqueAt(rpm);peakTorque=Math.Max(peakTorque,tq);peakHp=Math.Max(peakHp,tq*rpm/7127);
            }
            Label(content,$"{GarageManager.CarNames[garage.Snapshot.CarIndex]}   /   {peakHp:0} HP   /   {peakTorque:0} NM",.1f,.83f,.9f,1,23);
            var rt=Box(content,"Dyno plot",new Vector2(.08f,.18f),new Vector2(.92f,.80f),Color.clear);
            var graph=rt.gameObject.AddComponent<DynoGraph>();graph.Configure(spec);
            Label(content,$"{spec.IdleRpm:0} RPM                         ENGINE SPEED                         {spec.RedlineRpm:0} RPM",.08f,.02f,.92f,.15f,15);
            message.text="GOLD: torque (Nm)   BLUE: power (HP)   |   Separate normalized scales. Full-throttle estimate, NOS off.";
        }
        private RectTransform Box(Transform parent,string name,Vector2 min,Vector2 max,Color color)
        {
            var go=new GameObject(name,typeof(RectTransform));go.transform.SetParent(parent,false);
            var rt=(RectTransform)go.transform;rt.anchorMin=min;rt.anchorMax=max;rt.offsetMin=rt.offsetMax=Vector2.zero;
            if(color.a>0){var image=go.AddComponent<Image>();image.color=color;image.raycastTarget=false;}return rt;
        }
        private Text Label(Transform parent,string value,float x,float y,float xx,float yy,int size)
        {
            var rt=Box(parent,value,new Vector2(x,y),new Vector2(xx,yy),Color.clear);var t=rt.gameObject.AddComponent<Text>();
            t.font=font;t.text=value;t.fontSize=size;t.color=Color.white;t.alignment=TextAnchor.MiddleCenter;
            t.resizeTextForBestFit=true;t.resizeTextMinSize=10;t.resizeTextMaxSize=size;t.raycastTarget=false;return t;
        }
        private Button Btn(Transform parent,string name,float x,float y,float xx,float yy,Action action)
        {
            var rt=Box(parent,name,new Vector2(x,y),new Vector2(xx,yy),new Color(.18f,.23f,.28f));rt.GetComponent<Image>().raycastTarget=true;
            var b=rt.gameObject.AddComponent<Button>();b.onClick.AddListener(()=>action());
            var nav=b.navigation;nav.mode=Navigation.Mode.None;b.navigation=nav;Label(rt,name,.02f,.02f,.98f,.98f,18);return b;
        }
    }
    public sealed class DynoGraph : MaskableGraphic
    {
        private VehicleSpec spec;
        public void Configure(VehicleSpec value){spec=value.Copy();raycastTarget=false;SetVerticesDirty();}
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();if(spec==null)return;Rect rect=rectTransform.rect;
            for(int i=0;i<=4;i++)
            {
                float y=rect.yMin+rect.height*i/4;
                Line(vh,new Vector2(rect.xMin,y),new Vector2(rect.xMax,y),new Color(.25f,.3f,.35f),1);
            }
            var sim=new DragSimulation(spec);double maxHp=0;
            for(int i=0;i<=100;i++){double rpm=spec.IdleRpm+(spec.RedlineRpm-spec.IdleRpm)*i/100;maxHp=Math.Max(maxHp,sim.TorqueAt(rpm)*rpm/7127);}
            Vector2 torque=Vector2.zero,power=Vector2.zero;
            for(int i=0;i<=100;i++)
            {
                double rpm=spec.IdleRpm+(spec.RedlineRpm-spec.IdleRpm)*i/100;double tq=sim.TorqueAt(rpm);
                float x=rect.xMin+rect.width*i/100;
                var a=new Vector2(x,rect.yMin+(float)(tq/spec.PeakTorqueNm)*rect.height*.95f);
                var b=new Vector2(x,rect.yMin+(float)(tq*rpm/7127/maxHp)*rect.height*.95f);
                if(i>0){Line(vh,torque,a,new Color(1,.76f,.34f),3);Line(vh,power,b,new Color(.3f,.8f,1),3);}torque=a;power=b;
            }
        }
        private static void Line(VertexHelper vh,Vector2 a,Vector2 b,Color color,float width)
        {
            Vector2 delta=b-a;Vector2 normal=new Vector2(-delta.y,delta.x).normalized*width*.5f;int start=vh.currentVertCount;
            vh.AddVert(a-normal,color,Vector2.zero);vh.AddVert(a+normal,color,Vector2.zero);
            vh.AddVert(b+normal,color,Vector2.zero);vh.AddVert(b-normal,color,Vector2.zero);
            vh.AddTriangle(start,start+1,start+2);vh.AddTriangle(start,start+2,start+3);
        }
    }
}
