using System;
using Newtonsoft.Json;
namespace NeonQuarter
{
    [Serializable, JsonObject(MemberSerialization.OptIn)]
    public sealed class ProgressData
    {
        [JsonProperty] public int SchemaVersion = 3;
        [JsonProperty] public int Credits = 2500;
        [JsonProperty] public int EngineLevel;
        [JsonProperty] public int TireLevel;
        [JsonProperty] public int NosLevel;
        [JsonProperty] public int PaintIndex;
        [JsonProperty] public int CarIndex;
        [JsonProperty] public int Races;
        [JsonProperty] public int Wins;
        [JsonProperty] public double BestSeconds;
        [JsonProperty] public float Volume = .65f;
        [JsonProperty] public float MusicLevel=1, SfxLevel=1;
        [JsonProperty] public bool Haptics = true;
        [JsonProperty] public int OwnedCars = 1;
        [JsonProperty] public double FinalDrive = 4.1;
        [JsonProperty] public double[] GearRatios = {3.25,2.12,1.55,1.18,.94,.78};
        [JsonProperty] public CarBuild[] Builds = {new CarBuild(),new CarBuild(),new CarBuild()};
        public void StoreCurrentBuild()
        {
            if(Builds==null||Builds.Length!=3||CarIndex<0||CarIndex>2||Builds[CarIndex]==null)throw new InvalidOperationException("Invalid build inventory.");
            var b=Builds[CarIndex];b.EngineLevel=EngineLevel;b.TireLevel=TireLevel;b.NosLevel=NosLevel;b.PaintIndex=PaintIndex;
            b.FinalDrive=FinalDrive;b.GearRatios=GearRatios==null?null:(double[])GearRatios.Clone();
        }
        public void SelectBuild(int index)
        {
            StoreCurrentBuild();CarIndex=index;var b=Builds[index];EngineLevel=b.EngineLevel;TireLevel=b.TireLevel;
            NosLevel=b.NosLevel;PaintIndex=b.PaintIndex;FinalDrive=b.FinalDrive;GearRatios=(double[])b.GearRatios.Clone();
        }
        public ProgressData Copy()
        {
            var copy=(ProgressData)MemberwiseClone();
            if(Builds!=null){copy.Builds=new CarBuild[Builds.Length];for(int i=0;i<Builds.Length;i++)copy.Builds[i]=Builds[i]?.Copy();}
            copy.GearRatios=GearRatios==null?null:(double[])GearRatios.Clone();return copy;
        }
        public void Migrate()
        {
            if(SchemaVersion==1){OwnedCars=7;SchemaVersion=2;}
            if(SchemaVersion==2)
            {
                Builds=new[]{new CarBuild(),new CarBuild(),new CarBuild()};
                StoreCurrentBuild();var legacy=Builds[CarIndex].Copy();
                for(int i=0;i<3;i++)if((OwnedCars&(1<<i))!=0)Builds[i]=legacy.Copy();
                SchemaVersion=3;
            }
        }
        public void Validate()
        {
            if(Builds==null||Builds.Length!=3)throw new InvalidOperationException("Invalid build inventory.");
            foreach(var b in Builds){if(b==null)throw new InvalidOperationException("Missing car build.");b.Validate();}
            if (SchemaVersion != 3) throw new InvalidOperationException("Unsupported save version: " + SchemaVersion);
            if(OwnedCars<1 || OwnedCars>7 || CarIndex<0 || CarIndex>2 || (OwnedCars & (1<<CarIndex))==0 ||
               !VehicleSpec.Finite(FinalDrive) || FinalDrive<2 || FinalDrive>6 || GearRatios==null || GearRatios.Length!=6)
                throw new InvalidOperationException("Invalid garage configuration.");
            for(int i=0;i<6;i++)
                if(!VehicleSpec.Finite(GearRatios[i]) || GearRatios[i]<.5 || GearRatios[i]>4.5 || (i>0 && GearRatios[i]>=GearRatios[i-1]))
                    throw new InvalidOperationException("Gear ratios must descend from first to sixth.");
            if(!VehicleSpec.Finite(MusicLevel)||MusicLevel<0||MusicLevel>1||!VehicleSpec.Finite(SfxLevel)||SfxLevel<0||SfxLevel>1)throw new InvalidOperationException("Invalid audio level.");
            if (Credits < 0 || Credits > 100000000 || EngineLevel < 0 || EngineLevel > 5 ||
                TireLevel < 0 || TireLevel > 5 || NosLevel < 0 || NosLevel > 5 || PaintIndex < 0 || PaintIndex > 5 ||
                CarIndex < 0 || CarIndex > 2 || Races < 0 || Wins < 0 || Wins > Races ||
                !VehicleSpec.Finite(BestSeconds) || BestSeconds < 0 ||
                float.IsNaN(Volume) || float.IsInfinity(Volume) || Volume < 0 || Volume > 1)
                throw new InvalidOperationException("Save data failed validation.");
        }
    }
}
