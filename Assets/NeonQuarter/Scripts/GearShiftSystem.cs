using System;
using UnityEngine;
namespace NeonQuarter
{
    public sealed class GearShiftSystem : MonoBehaviour
    {
        public int Gear { get; private set; } = 1;
        public bool IsShifting => remaining > 0;
        public bool LastShiftPerfect { get; private set; }
        public event Action<bool> Shifted;
        private float remaining;
        private int gears = 6;
        public void Configure(int count) { gears = Mathf.Max(1, count); ResetGear(); }
        public void ResetGear() { Gear = 1; remaining = 0; LastShiftPerfect = false; }
        public bool RequestShift(int direction, float clutch, float rpm, float redline, float speed, VehicleSpec spec)
        {
            if ((direction != 1 && direction != -1) || IsShifting || !VehicleSpec.Finite(clutch) || !VehicleSpec.Finite(rpm) || !VehicleSpec.Finite(speed) || speed < 0 || clutch < .75f) return false;
            int next = Gear + direction;
            if (next < 0 || next > gears) return false;
            double predicted = next == 0 ? 0 : speed / (2 * Math.PI * spec.WheelRadiusM) * 60 * spec.Ratios[next - 1] * spec.FinalDrive;
            if (next > 0 && predicted > redline) return false;
            LastShiftPerfect = Gear > 0 && direction > 0 && rpm >= redline * .84f && rpm <= redline * .96f;
            Gear = next; remaining = LastShiftPerfect ? .10f : .20f;
            Shifted?.Invoke(LastShiftPerfect); return true;
        }
        public void Tick(float dt) => remaining = Mathf.Max(0, remaining - dt);
    }
}
