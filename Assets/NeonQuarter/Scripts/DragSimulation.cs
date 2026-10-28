using System;
namespace NeonQuarter
{
    /// <summary>Longitudinal SI-unit simulation. No wheel-collider or frame-rate dependency.</summary>
    public sealed class DragSimulation
    {
        public VehicleSpec Spec { get; }
        public double Rpm { get; private set; }
        public double SpeedMps { get; private set; }
        public double DistanceM { get; private set; }
        public double NosRemaining { get; private set; }
        public bool NosActive { get; private set; }
        public bool PerfectLaunch { get; private set; }
        public double WheelSlip { get; private set; }
        public bool Launched { get; private set; }
        public double ClutchEngagement { get; private set; }
        public bool Bogging { get; private set; }
        public double TireTemperature { get; private set; } = 25;
        public double GripMultiplier => TireTemperature <= 80 ? 1 + (TireTemperature-25)/55*.12 : 1.12-(TireTemperature-80)/60*.32;
        public void UpdateTires(double dt, bool burnout)
        {
            if(!VehicleSpec.Finite(dt)||dt<=0||dt>.05)throw new ArgumentOutOfRangeException(nameof(dt));
            TireTemperature=Clamp(TireTemperature+(burnout?14:-(TireTemperature-25)*.025)*dt,25,140);
        }
        private double launchBoost, lastClutch = 1;
        public DragSimulation(VehicleSpec spec)
        {
            if (spec == null) throw new ArgumentNullException(nameof(spec));
            Spec = spec.Copy(); Spec.Validate(); Reset();
        }
        public void Reset()
        {
            Rpm = Spec.IdleRpm; SpeedMps = DistanceM = launchBoost = WheelSlip = 0;
            TireTemperature = 25;
            ClutchEngagement = 0; Bogging = false;
            NosRemaining = Spec.NosSeconds; NosActive = PerfectLaunch = Launched = false; lastClutch = 1;
        }
        public double TorqueAt(double rpm)
        {
            double t = Clamp(rpm / Spec.RedlineRpm, 0, 1);
            return Spec.PeakTorqueNm * Clamp(1 - 1.6 * (t - 0.62) * (t - 0.62), 0.45, 1);
        }
        public void Step(double dt, double throttle, double brake, double clutch, int gear, bool nos, bool canMove)
        {
            if (!VehicleSpec.Finite(dt) || dt <= 0 || dt > .05) throw new ArgumentOutOfRangeException(nameof(dt));
            throttle = Safe01(throttle); brake = Safe01(brake); clutch = Safe01(clutch);
            if (gear < 0 || gear > Spec.Ratios.Length) throw new ArgumentOutOfRangeException(nameof(gear));
            // The top quarter of pedal travel fully disengages the clutch.
            double bite = Clamp((.75 - clutch) / .75, 0, 1);
            double engagement = gear == 0 ? 0 : bite * bite * (3 - 2 * bite);
            ClutchEngagement = engagement;
            if (canMove && !Launched && gear == 1 && lastClutch > .5 && clutch <= .5 && throttle > .2)
            {
                Launched = true; PerfectLaunch = Rpm >= 3600 && Rpm <= 4600;
                launchBoost = PerfectLaunch ? .65 : 0;
            }
            lastClutch = clutch;
            double freeRpm = Spec.IdleRpm + throttle * (Spec.RedlineRpm - Spec.IdleRpm + 300);
            double ratio = gear == 0 ? 0 : Spec.Ratios[gear - 1] * Spec.FinalDrive;
            double wheelRpm = SpeedMps / (2 * Math.PI * Spec.WheelRadiusM) * 60 * ratio;
            // A slipping clutch below lock-up speed permits a drag launch without an artificial stall.
            double coupled = Math.Max(Spec.IdleRpm, Math.Max(wheelRpm, 2800 * throttle * Math.Max(0, 1 - SpeedMps / 12)));
            double target = canMove ? freeRpm + (coupled - freeRpm) * engagement : freeRpm;
            Rpm += (target - Rpm) * (1 - Math.Exp(-dt * 11));
            bool limiter = Rpm >= Spec.RedlineRpm;
            Rpm = Clamp(Rpm, Spec.IdleRpm, Spec.RedlineRpm + 220);
            NosActive = canMove && nos && NosRemaining > 0 && throttle > .8 && engagement > .8 && gear > 0 && Rpm > 2800;
            double nitroDuty = NosActive ? Math.Min(1, NosRemaining / dt) : 0;
            if (NosActive) NosRemaining = Math.Max(0, NosRemaining - dt);
            // Simplified launch bogging; idle recovery avoids a mandatory engine restart.
            double bogCeiling = Spec.IdleRpm + (Spec.RedlineRpm - Spec.IdleRpm) * .18;
            Bogging = canMove && engagement > .8 && SpeedMps < 8 && throttle > .2 && Rpm < bogCeiling;
            double lowRpmTorque = Bogging ? Clamp((Rpm - Spec.IdleRpm) / (bogCeiling - Spec.IdleRpm), .35, 1) : 1;
            double force = lowRpmTorque * TorqueAt(Rpm) * throttle * ratio * .88 / Spec.WheelRadiusM * engagement;
            force *= (limiter ? .2 : 1) * (1 + (Spec.NosMultiplier - 1) * nitroDuty);
            double traction = Spec.MassKg * 9.81 * Spec.TireGrip * GripMultiplier * .64 * (launchBoost > 0 ? 1.14 : 1);
            WheelSlip = Math.Max(0, force / Math.Max(1, traction) - 1);
            // Excess slip reduces delivered grip, with a bounded penalty.
            force = Math.Min(force, traction) / (1 + Math.Min(WheelSlip, 2) * .18);
            launchBoost = Math.Max(0, launchBoost - dt);
            if (!canMove) { NosActive = false; return; }
            double resistance = .5 * 1.225 * Spec.DragArea * SpeedMps * SpeedMps + Spec.MassKg * 9.81 * .014;
            double braking = brake * Spec.MassKg * 9.81 * 1.1;
            double old = SpeedMps;
            SpeedMps = Math.Max(0, SpeedMps + (force - resistance - braking) / Spec.MassKg * dt);
            DistanceM += (old + SpeedMps) * .5 * dt;
        }
        private static double Safe01(double x) => VehicleSpec.Finite(x) ? Clamp(x, 0, 1) : 0;
        private static double Clamp(double x, double lo, double hi) => Math.Max(lo, Math.Min(hi, x));
    }
}
