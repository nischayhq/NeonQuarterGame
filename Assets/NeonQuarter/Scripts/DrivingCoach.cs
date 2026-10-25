namespace NeonQuarter
{
    public enum DrivingCue { Hidden, RaiseLaunchRpm, LaunchReady, LowerLaunchRpm, Accelerate, ShiftNow, ShiftLate, Shifting, TopGear }
    /// <summary>Presentation-only guidance; never applies inputs or changes simulation state.</summary>
    public static class DrivingCoach
    {
        public static DrivingCue Evaluate(RaceState state, bool paused, bool inGarage,
            double rpm, double redline, int gear, int gearCount, bool shifting)
        {
            if (paused || inGarage || state == RaceState.Finished ||
                !VehicleSpec.Finite(rpm) || !VehicleSpec.Finite(redline) || redline <= 0 ||
                gear < 1 || gearCount < 1 || gear > gearCount) return DrivingCue.Hidden;
            if (state == RaceState.Ready || state == RaceState.Countdown)
                return rpm < 3600 ? DrivingCue.RaiseLaunchRpm :
                    rpm <= 4600 ? DrivingCue.LaunchReady : DrivingCue.LowerLaunchRpm;
            if (state != RaceState.Racing) return DrivingCue.Hidden;
            if (shifting) return DrivingCue.Shifting;
            if (gear == gearCount) return DrivingCue.TopGear;
            // Match GearShiftSystem's float thresholds, including inclusive boundaries.
            float current = (float)rpm, limit = (float)redline;
            return current < limit * .84f ? DrivingCue.Accelerate :
                current <= limit * .96f ? DrivingCue.ShiftNow : DrivingCue.ShiftLate;
        }
        public static string Message(DrivingCue cue)
        {
            switch (cue)
            {
                case DrivingCue.RaiseLaunchRpm: return "HOLD CLUTCH + GAS  /  TARGET 3600-4600 RPM";
                case DrivingCue.LaunchReady: return "LAUNCH ZONE  /  RELEASE CLUTCH ON GREEN";
                case DrivingCue.LowerLaunchRpm: return "EASE GAS  /  TARGET 3600-4600 RPM";
                case DrivingCue.Accelerate: return "BUILD REVS";
                case DrivingCue.ShiftNow: return "SHIFT WINDOW  /  CLUTCH + UP";
                case DrivingCue.ShiftLate: return "LATE SHIFT  /  CLUTCH + UP";
                case DrivingCue.Shifting: return "SHIFTING";
                case DrivingCue.TopGear: return "TOP GEAR";
                default: return "";
            }
        }
    }
}
