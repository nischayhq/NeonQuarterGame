using UnityEngine;
namespace NeonQuarter
{
    [RequireComponent(typeof(GearShiftSystem))]
    public sealed class CarPhysicsController : MonoBehaviour
    {
        public DragSimulation Simulation { get; private set; }
        public GearShiftSystem Transmission { get; private set; }
        public float Rpm => (float)Simulation.Rpm;
        public float SpeedKph => (float)Simulation.SpeedMps * 3.6f;
        public void Configure(VehicleSpec spec)
        {
            Transmission = GetComponent<GearShiftSystem>();
            Simulation = new DragSimulation(spec); Transmission.Configure(spec.Ratios.Length);
        }
        // RaceDirector owns the only fixed clock for both vehicles and crossing interpolation.
        public void Simulate(float dt, float throttle, float brake, float clutch, bool nos, bool canMove)
        {
            Transmission.Tick(dt);
            Simulation.Step(dt, throttle, brake, Transmission.IsShifting ? 1 : clutch, Transmission.Gear, nos, canMove);
        }
        public bool Shift(int direction, float clutch) => Transmission.RequestShift(direction, clutch, Rpm,
            (float)Simulation.Spec.RedlineRpm, (float)Simulation.SpeedMps, Simulation.Spec);
    }
}
