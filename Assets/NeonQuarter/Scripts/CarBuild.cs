using System;
using Newtonsoft.Json;
namespace NeonQuarter
{
    [Serializable,JsonObject(MemberSerialization.OptIn)]
    public sealed class CarBuild
    {
        [JsonProperty] public int EngineLevel,TireLevel,NosLevel,PaintIndex,WheelStyle,BodyKit;
        [JsonProperty] public int OwnedWheels=1,OwnedKits=1;
        [JsonProperty] public double FinalDrive=4.1;
        [JsonProperty] public double[] GearRatios={3.25,2.12,1.55,1.18,.94,.78};
        public CarBuild Copy(){var n=(CarBuild)MemberwiseClone();n.GearRatios=GearRatios==null?null:(double[])GearRatios.Clone();return n;}
        public void Validate()
        {
            if(EngineLevel<0||EngineLevel>5||TireLevel<0||TireLevel>5||NosLevel<0||NosLevel>5||PaintIndex<0||PaintIndex>5||
               WheelStyle<0||WheelStyle>2||BodyKit<0||BodyKit>2||OwnedWheels<1||OwnedWheels>7||OwnedKits<1||OwnedKits>7||
               (OwnedWheels&(1<<WheelStyle))==0||(OwnedKits&(1<<BodyKit))==0||
               !VehicleSpec.Finite(FinalDrive)||FinalDrive<2||FinalDrive>6||GearRatios==null||GearRatios.Length!=6)
                throw new InvalidOperationException("Invalid car build.");
            for(int i=0;i<6;i++)if(!VehicleSpec.Finite(GearRatios[i])||GearRatios[i]<.5||GearRatios[i]>4.5||(i>0&&GearRatios[i]>=GearRatios[i-1]))
                throw new InvalidOperationException("Invalid gear order.");
        }
    }
}
