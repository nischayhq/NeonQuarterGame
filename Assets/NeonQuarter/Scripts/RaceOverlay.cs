using System;
using UnityEngine;
using UnityEngine.UI;
namespace NeonQuarter
{
    public static class RaceSignals
    {
        // Lamps: amber 1/2/3, green, red. All driven by the authoritative race clock.
        public static bool Lit(int lamp,RaceState state,float countdown,bool falseStart)
        {
            if(lamp==4)return falseStart;
            if(falseStart)return false;
            if(lamp==3)return state==RaceState.Racing;
            return state==RaceState.Countdown && lamp>=0 && lamp<3 && countdown<=3-lamp;
        }
    }
    public sealed class RaceOverlay : MonoBehaviour
    {
        private RaceDirector race;
        private Func<bool> garageOpen;
        private Font font;
        private GarageArtwork artwork;
        private Text playerElapsed,rivalElapsed;
        private RectTransform tree,results;
        private Text title,figures,receipt,nextLabel,drivingReview;
        private readonly Image[] lamps=new Image[5];
        private RaceState previous;
        public void Configure(Transform parent,RaceDirector director,Func<bool> inGarage,Action again,Action garage,GarageArtwork sharedArtwork)
        {
            artwork=sharedArtwork;race=director;garageOpen=inGarage;font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            tree=Panel(parent,"Starting tree",.025f,.51f,.085f,.79f,new Color(.04f,.05f,.07f,.95f));
            artwork.Style(tree.GetComponent<Image>());
            for(int i=0;i<5;i++)
            {
                lamps[i]=Panel(tree,"Lamp "+i,.23f,.80f-i*.18f,.77f,.94f-i*.18f,Color.gray).GetComponent<Image>();
                lamps[i].sprite=artwork.Lamp;lamps[i].preserveAspect=true;
            }
            results=Panel(parent,"Race results",.22f,.33f,.78f,.80f,new Color(.04f,.06f,.08f,.98f));
            results.GetComponent<Image>().raycastTarget=true;artwork.Style(results.GetComponent<Image>());
            Panel(results,"Result accent",.04f,.975f,.96f,.985f,new Color(1,.76f,.34f));
            title=Label(results,"",.04f,.81f,.96f,.97f,26);title.color=new Color(1,.79f,.37f);
            Label(results,"YOUR TIME",.04f,.71f,.49f,.80f,12).color=new Color(.38f,.86f,.73f);
            Label(results,"RIVAL TIME",.51f,.71f,.96f,.80f,12).color=new Color(.63f,.72f,.78f);
            playerElapsed=Label(results,"--",.04f,.51f,.49f,.72f,36);
            rivalElapsed=Label(results,"--",.51f,.51f,.96f,.72f,30);
            figures=Label(results,"",.04f,.43f,.96f,.52f,14);
            drivingReview=Label(results,"",.04f,.30f,.96f,.43f,14);
            drivingReview.gameObject.name="Driving review";
            receipt=Label(results,"",.04f,.19f,.96f,.30f,17);receipt.color=new Color(.38f,.86f,.73f);
            nextLabel=Button(results,"RACE AGAIN",.04f,.035f,.48f,.17f,again);
            Button(results,"WORKSHOP",.52f,.035f,.96f,.17f,garage);
            tree.gameObject.SetActive(false);results.gameObject.SetActive(false);
        }
        private void Update()
        {
            if(race==null)return;
            bool hidden=garageOpen()||race.Paused;
            tree.gameObject.SetActive(!hidden&&(race.State==RaceState.Ready||race.State==RaceState.Countdown||(race.State==RaceState.Racing&&race.Elapsed<1.5)));
            for(int i=0;i<5;i++)
            {
                Color lit=i<3?new Color(1,.7f,.12f):i==3?new Color(.2f,1,.4f):new Color(1,.15f,.1f);
                lamps[i].color=RaceSignals.Lit(i,race.State,race.Countdown,race.FalseStart)?lit:new Color(.16f,.18f,.19f);
            }
            bool show=!hidden&&race.State==RaceState.Finished;
            if(show&&(!results.gameObject.activeSelf||previous!=RaceState.Finished))
            {
                title.text=race.Result;
                nextLabel.text=race.IsPractice?"PRACTICE AGAIN":race.CanAdvanceRound?"NEXT ROUND":"QUICK RACE";
                string player=race.PlayerTime>0?race.PlayerTime.ToString("0.000")+" s":"DNF";
                string rival=race.RivalTime>0?race.RivalTime.ToString("0.000")+" s":"DNF";
                string reaction=race.ReactionSeconds>=0?race.ReactionSeconds.ToString("0.000")+" s":"--";
                playerElapsed.text=player;rivalElapsed.text=rival;
                figures.text=$"REACTION  {reaction}     /     TRAP SPEED  {race.TrapSpeedKph:0.0} KM/H";
                drivingReview.text=$"PERFECT UPSHIFTS  {race.PerfectShiftCount}/{race.UpshiftCount}   /   REJECTED SHIFTS  {race.RejectedShiftCount}\n"+race.DrivingTip;
                receipt.text=race.IsPractice?"PRACTICE / CAREER STATS UNCHANGED":race.ResultSaved?"SAVED  /  +"+race.RewardCredits.ToString("N0")+" CR":"SAVE FAILED / REWARD NOT CREDITED";
            }
            results.gameObject.SetActive(show);previous=race.State;
        }
        private RectTransform Panel(Transform parent,string name,float x,float y,float xx,float yy,Color color)
        {
            var go=new GameObject(name,typeof(RectTransform));go.transform.SetParent(parent,false);
            var rt=(RectTransform)go.transform;rt.anchorMin=new Vector2(x,y);rt.anchorMax=new Vector2(xx,yy);rt.offsetMin=rt.offsetMax=Vector2.zero;
            if(color.a>0){var img=go.AddComponent<Image>();img.color=color;img.raycastTarget=false;}
            return rt;
        }
        private Text Label(Transform parent,string text,float x,float y,float xx,float yy,int size)
        {
            var rt=Panel(parent,"Label",x,y,xx,yy,Color.clear);var label=rt.gameObject.AddComponent<Text>();
            label.font=font;label.text=text;label.fontSize=size;label.color=Color.white;label.alignment=TextAnchor.MiddleCenter;
            label.resizeTextForBestFit=true;label.resizeTextMinSize=11;label.resizeTextMaxSize=size;label.raycastTarget=false;return label;
        }
        private Text Button(Transform parent,string text,float x,float y,float xx,float yy,Action action)
        {
            var rt=Panel(parent,text,x,y,xx,yy,new Color(.19f,.25f,.29f));rt.GetComponent<Image>().raycastTarget=true;
            artwork.Style(rt.GetComponent<Image>());
            var b=rt.gameObject.AddComponent<Button>();b.onClick.AddListener(()=>action());
            var nav=b.navigation;nav.mode=Navigation.Mode.None;b.navigation=nav;return Label(rt,text,0,0,1,1,19);
        }
    }
}

