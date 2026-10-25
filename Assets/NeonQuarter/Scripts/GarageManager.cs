using System;
using UnityEngine;
namespace NeonQuarter
{
    public enum UpgradePart { Engine, Tires, Nos }
    public sealed class GarageManager
    {
        private readonly SaveSystem saves;
        private ProgressData data;
        public ProgressData Snapshot => data.Copy();
        public float Volume => data.Volume;
        public float MusicVolume=>data.Volume*data.MusicLevel;
        public float SfxVolume=>data.Volume*data.SfxLevel;
        public bool Haptics => data.Haptics;
        public string LastError { get; private set; }
        public event Action Changed;
        public GarageManager(SaveSystem saves) { this.saves = saves; data = saves.Load(); }
        public int Level(UpgradePart part) => part == UpgradePart.Engine ? data.EngineLevel : part == UpgradePart.Tires ? data.TireLevel : data.NosLevel;
        public int Cost(UpgradePart part) => Level(part) >= 5 ? 0 : (Level(part) + 1) * (part == UpgradePart.Engine ? 650 : 450);
        public bool Buy(UpgradePart part)
        {
            if (!Enum.IsDefined(typeof(UpgradePart), part)) return false;
            int price = Cost(part); if (price == 0 || data.Credits < price) return false;
            var next = data.Copy(); next.Credits -= price;
            if (part == UpgradePart.Engine) next.EngineLevel++; else if (part == UpgradePart.Tires) next.TireLevel++; else next.NosLevel++;
            return Commit(next);
        }
        public bool CyclePaint() { var n = data.Copy(); n.PaintIndex = (n.PaintIndex + 1) % 6; return Commit(n); }
        public bool CycleCar()
        {
            for(int offset=1;offset<=3;offset++)
            {int index=(data.CarIndex+offset)%3;if(OwnsCar(index))return SelectCar(index);}
            return false;
        }
        public static readonly string[] CarNames={"KITE GT","IRON V8","SPARROW RS"};
        public static int CarPrice(int index)=>index==0?0:index==1?6000:4000;
        public bool OwnsCar(int index)=>index>=0 && index<3 && (data.OwnedCars & (1<<index))!=0;
        public bool SelectCar(int index)
        {
            if(!OwnsCar(index))return false;var next=data.Copy();next.SelectBuild(index);return Commit(next);
        }
        public bool BuyCar(int index)
        {
            if(index<0 || index>=3 || OwnsCar(index) || data.Credits<CarPrice(index))return false;
            var next=data.Copy();next.Credits-=CarPrice(index);next.OwnedCars|=1<<index;next.SelectBuild(index);return Commit(next);
        }
        public bool SetTune(double finalDrive,double[] ratios)
        {
            var next=data.Copy();next.FinalDrive=finalDrive;next.GearRatios=ratios==null?null:(double[])ratios.Clone();
            try{next.Validate();}catch(InvalidOperationException){return false;}
            return Commit(next);
        }
        public CarBuild CurrentBuild=>data.Builds[data.CarIndex].Copy();
        public static int CosmeticPrice(bool wheels,int style)=>style==0?0:(wheels?400:700)*style;
        public bool EquipCosmetic(bool wheels,int style)
        {
            if(style<0||style>2)return false;
            var next=data.Copy();var build=next.Builds[next.CarIndex];int mask=wheels?build.OwnedWheels:build.OwnedKits;
            int cost=(mask&(1<<style))!=0?0:CosmeticPrice(wheels,style);
            if(next.Credits<cost)return false;next.Credits-=cost;
            if(wheels){build.OwnedWheels|=1<<style;build.WheelStyle=style;}
            else{build.OwnedKits|=1<<style;build.BodyKit=style;}
            return Commit(next);
        }
        public bool SetAudioLevels(float music,float sfx)
        {
            if(float.IsNaN(music)||float.IsInfinity(music)||music<0||music>1||float.IsNaN(sfx)||float.IsInfinity(sfx)||sfx<0||sfx>1)return false;
            var n=data.Copy();n.MusicLevel=music;n.SfxLevel=sfx;return Commit(n);
        }
        public bool SetAudio(bool muted) { var n = data.Copy(); n.Volume = muted ? 0 : .65f; return Commit(n); }
        public bool SetHaptics(bool value) { var n = data.Copy(); n.Haptics = value; return Commit(n); }
        public bool RecordRace(bool win, double seconds, bool valid, int tournamentBonus=0)
        {
            if(tournamentBonus!=0 && (tournamentBonus!=2000||!win||!valid))throw new ArgumentOutOfRangeException(nameof(tournamentBonus));
            var n = data.Copy(); n.Races++;
            if (valid)
            {
                if (win) n.Wins++;
                n.Credits = Math.Min(100000000, n.Credits + (win ? 1000+tournamentBonus : 250));
                if (n.BestSeconds == 0 || seconds < n.BestSeconds) n.BestSeconds = seconds;
            }
            return Commit(n);
        }
        private bool Commit(ProgressData next)
        {
            try { next.StoreCurrentBuild();saves.Save(next); data = next; LastError = null; Changed?.Invoke(); return true; }
            catch (Exception e) when (e is System.IO.IOException || e is UnauthorizedAccessException)
            { LastError = "Progress not saved: " + e.Message; return false; }
        }
        public VehicleSpec BuildSpec()
        {
            var spec = new VehicleSpec();
            if (data.CarIndex == 1) { spec.MassKg = 1290; spec.PeakTorqueNm = 270; }
            if (data.CarIndex == 2) { spec.MassKg = 1050; spec.PeakTorqueNm = 225; }
            spec.PeakTorqueNm *= 1 + data.EngineLevel * .12;
            spec.TireGrip += data.TireLevel * .10;
            spec.NosSeconds += data.NosLevel * .6; spec.NosMultiplier += data.NosLevel * .06;
            spec.FinalDrive=data.FinalDrive;spec.Ratios=(double[])data.GearRatios.Clone();return spec;
        }
        public Color Paint => Palette[data.PaintIndex];
        public static readonly Color[] Palette = { new Color(.15f,.9f,.8f), new Color(1,.25f,.45f),
            new Color(.55f,.4f,1), new Color(1,.72f,.22f), new Color(.92f,.95f,1), new Color(.2f,.5f,1) };
    }
}
