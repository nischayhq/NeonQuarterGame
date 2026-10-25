using System;
namespace NeonQuarter
{
    [Serializable]
    public sealed class VehicleSpec
    {
        public double MassKg = 1180, PeakTorqueNm = 245, IdleRpm = 950, RedlineRpm = 7800;
        public double FinalDrive = 4.1, WheelRadiusM = 0.31, DragArea = 0.67, TireGrip = 1.12;
        public double NosSeconds = 4.5, NosMultiplier = 1.4;
        public double[] Ratios = { 3.25, 2.12, 1.55, 1.18, 0.94, 0.78 };
        public VehicleSpec Copy() => new VehicleSpec
        {
            MassKg = MassKg, PeakTorqueNm = PeakTorqueNm, IdleRpm = IdleRpm,
            RedlineRpm = RedlineRpm, FinalDrive = FinalDrive, WheelRadiusM = WheelRadiusM,
            DragArea = DragArea, TireGrip = TireGrip, NosSeconds = NosSeconds,
            NosMultiplier = NosMultiplier, Ratios = (double[])Ratios.Clone()
        };
        public void Validate()
        {
            if (!Finite(MassKg) || MassKg < 400 || !Finite(PeakTorqueNm) || PeakTorqueNm < 1 ||
                !Finite(IdleRpm) || IdleRpm < 100 || !Finite(RedlineRpm) || RedlineRpm <= IdleRpm ||
                !Finite(FinalDrive) || FinalDrive <= 0 || !Finite(WheelRadiusM) || WheelRadiusM <= 0 ||
                !Finite(DragArea) || DragArea < 0 || !Finite(TireGrip) || TireGrip <= 0 ||
                !Finite(NosSeconds) || NosSeconds < 0 || !Finite(NosMultiplier) || NosMultiplier < 1 ||
                Ratios == null || Ratios.Length == 0) throw new ArgumentException("Invalid vehicle configuration.");
            foreach (double r in Ratios) if (!Finite(r) || r <= 0) throw new ArgumentException("Invalid gear ratio.");
        }
        internal static bool Finite(double x) => !double.IsNaN(x) && !double.IsInfinity(x);
    }
}
