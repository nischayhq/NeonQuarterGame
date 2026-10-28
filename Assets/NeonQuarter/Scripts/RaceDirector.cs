using System;
using UnityEngine;
namespace NeonQuarter
{
    public enum DrivingMode { Beginner, Amateur, Expert }
    public enum RaceState { Ready, Countdown, Racing, Finished }
    public sealed class RaceDirector : MonoBehaviour
    {
        public DrivingMode Mode { get; private set; } = DrivingMode.Expert;
        public string ControlInstructions => Mode==DrivingMode.Beginner
            ? "BEGINNER: HOLD GAS / AUTO CLUTCH + SHIFTS / STAGE TO START"
            : Mode==DrivingMode.Amateur ? "AMATEUR: HOLD GAS / TAP +/- TO SHIFT / AUTO CLUTCH"
            : "EXPERT: CLUTCH + GAS / STAGE / RELEASE ON GREEN / CLUTCH + SHIFT";
        public void CycleDrivingMode()
        {
            if(State!=RaceState.Ready||Paused)return;
            Mode=(DrivingMode)(((int)Mode+1)%3);ResetRace();
        }
        public const double TrackMeters = 402.336;
        public RaceState State { get; private set; }
        public bool Paused { get; private set; }
        public float Countdown { get; private set; }
        public double Elapsed { get; private set; }
        public double PlayerTime { get; private set; }
        public double RivalTime { get; private set; }
        public string Result { get; private set; } = "";
        public event Action Completed;
        public event Action ControlsReset;
        public CarPhysicsController Player { get; private set; }
        public CarPhysicsController Rival { get; private set; }
        private GameInput input;
        private GarageManager garage;
        private bool paid, falseStart;
        private TournamentRun cup;
        private readonly RacePerformance performance=new RacePerformance();
        public int UpshiftCount=>performance.Upshifts;
        public int PerfectShiftCount=>performance.PerfectUpshifts;
        public int RejectedShiftCount=>performance.RejectedShifts;
        public string DrivingTip=>performance.Tip(FalseStart,PlayerTime>0,Player.Simulation.PerfectLaunch,ReactionSeconds);
        public bool IsPractice { get; private set; }
        public bool InTournament=>cup!=null;
        public bool CanAdvanceRound=>cup!=null&&cup.AwaitingNext;
        public string EventLabel=>IsPractice?"PRACTICE / NO REWARDS":cup==null?"QUICK RACE / 402 M":"NIGHT CUP / ROUND "+cup.Round+" OF 3";
        public void ToggleEvent()
        {
            if(State!=RaceState.Ready||Paused)return;
            if(IsPractice)IsPractice=false;
            else if(cup!=null){cup=null;IsPractice=true;}
            else cup=new TournamentRun();
            ResetGrid();
        }
        public void NextRace()
        {
            if(State!=RaceState.Finished)return;
            if(cup!=null&&cup.Advance())ResetGrid();else ResetRace();
        }
        public bool FalseStart => falseStart;
        public bool BurnoutActive => input!=null && !Paused && State==RaceState.Ready && input.Throttle>.5f && input.Brake>.5f && input.Clutch<.5f && Player.Transmission.Gear>0;
        public double ReactionSeconds { get; private set; } = -1;
        public float TrapSpeedKph { get; private set; }
        public int RewardCredits { get; private set; }
        public bool ResultSaved { get; private set; }
        public void Configure(CarPhysicsController player, CarPhysicsController rival, GameInput gameInput, GarageManager g)
        { Player = player; Rival = rival; input = gameInput; garage = g; ResetRace(); }
        public void ResetRace(){cup=null;ResetGrid();}
        private void ResetGrid()
        {
            ControlsReset?.Invoke();
            SetPaused(false); Player.Configure(garage.BuildSpec());
            var enemy = cup!=null?cup.RivalSpec():new VehicleSpec { PeakTorqueNm = 254, MassKg = 1200, TireGrip = 1.15 };
            Rival.Configure(enemy); State = RaceState.Ready; Countdown = 3; Elapsed = PlayerTime = RivalTime = 0;
            performance.Reset();ReactionSeconds=-1;TrapSpeedKph=0;RewardCredits=0;ResultSaved=false;
            Result = IsPractice?"PRACTICE / BURNOUT, STAGE, THEN RACE THE TRAINING RIVAL. NO REWARDS.":"BRAKE + GAS: BURNOUT. CLUTCH + GAS: READY TO STAGE."; paid = falseStart = false;
        }
        public void StartRace() { if (State == RaceState.Ready && !Paused) State = RaceState.Countdown; }
        public void SetPaused(bool value) { Paused = value; if(value)ControlsReset?.Invoke(); }
        private void OnApplicationPause(bool value) { if (value) SetPaused(true); }
        private void OnApplicationFocus(bool focus) { if (!focus) SetPaused(true); }
        private void Update()
        {
            if (input == null) return;
            if (input.ConsumePause()) SetPaused(!Paused);
            int shift = input.ConsumeShift();
            if (!Paused && (State == RaceState.Ready || State == RaceState.Countdown || State == RaceState.Racing) && shift != 0)
                {
                bool accepted=Player.Shift(shift, Mode==DrivingMode.Expert?input.Clutch:1);
                if(State==RaceState.Racing && PlayerTime==0)
                    performance.RecordShift(shift,accepted,Player.Transmission.LastShiftPerfect);
            }
        }
        private void FixedUpdate()
        {
            if (input == null || Paused || State == RaceState.Finished) return;
            float dt = Time.fixedDeltaTime;
            if (State == RaceState.Countdown)
            {
                if (Mode==DrivingMode.Expert && Player.Transmission.Gear>0 && input.Throttle > .2f && input.Clutch < .75f) falseStart = true;
                Countdown -= dt;
                if (Countdown <= 0)
                {
                    State = RaceState.Racing;
                    if (falseStart) { Finish("FALSE START • NO REWARD", false); return; }
                }
            }
            bool racing = State == RaceState.Racing;
            float effectiveClutch=Mode==DrivingMode.Expert?input.Clutch:
                (racing?Mathf.Max(input.Clutch,Mathf.Clamp01(1-(float)Elapsed/.45f)):BurnoutActive?0:1);
            if(racing && Mode==DrivingMode.Beginner && PlayerTime==0 &&
                (Player.Transmission.Gear==0 || Player.Rpm>Player.Simulation.Spec.RedlineRpm*.89f))
                Player.Shift(1,1);
            Player.Simulation.UpdateTires(dt,BurnoutActive);
            Rival.Simulation.UpdateTires(dt,false);
            if(racing && ReactionSeconds<0 && input.Throttle>.2f && effectiveClutch<.75f && Player.Transmission.Gear>0)
                ReactionSeconds=Elapsed;
            double oldP = Player.Simulation.DistanceM, oldR = Rival.Simulation.DistanceM;
            Player.Simulate(dt, input.Throttle, input.Brake, effectiveClutch, input.Nos, racing && PlayerTime == 0);
            // Rival uses the same drivetrain; clutch-in shifts still incur torque interruption.
            if (racing && Rival.Rpm > Rival.Simulation.Spec.RedlineRpm * .89f)
                Rival.Shift(1, 1);
            Rival.Simulate(dt, 1, 0, racing ? 0 : 1, racing && Elapsed > 2.5, racing && RivalTime == 0);
            if (!racing) return;
            if (PlayerTime == 0 && Player.Simulation.DistanceM >= TrackMeters)
                {PlayerTime = Elapsed + dt * Crossing(oldP, Player.Simulation.DistanceM);TrapSpeedKph=Player.SpeedKph;}
            if (RivalTime == 0 && Rival.Simulation.DistanceM >= TrackMeters)
                RivalTime = Elapsed + dt * Crossing(oldR, Rival.Simulation.DistanceM);
            Elapsed += dt;
            if (PlayerTime > 0 && RivalTime > 0)
                Finish(PlayerTime <= RivalTime ? "WIN • +1,000 CR" : "FINISH • +250 CR", true);
            else if (Elapsed >= 45) Finish("TIME LIMIT • NO REWARD", false);
        }
        private static double Crossing(double before, double after) => (TrackMeters - before) / Math.Max(.00001, after - before);
        private void Finish(string message, bool valid)
        {
            if (paid) return;
            State = RaceState.Finished; ControlsReset?.Invoke(); paid = true; Result = message;
            // Practice never calls the persistence path, including false starts and timeouts.
            if(IsPractice)
            {
                Result=valid?"PRACTICE COMPLETE / NO REWARDS":message+" / PRACTICE";
                Completed?.Invoke();
                return;
            }
            bool won=valid && PlayerTime<=RivalTime;
            int bonus=cup==null?0:cup.BonusFor(won);
            int balanceBefore=garage.Snapshot.Credits;
            ResultSaved=garage.RecordRace(won,PlayerTime,valid,bonus);
            if(cup!=null)
            {
                cup.Settle(won,ResultSaved);
                Result=cup.Champion?"NIGHT CUP CHAMPION":cup.AwaitingNext?"ROUND WON - NEXT ROUND READY":valid?"ELIMINATED FROM NIGHT CUP":message+" / CUP ENDED";
            }
            RewardCredits=ResultSaved?garage.Snapshot.Credits-balanceBefore:0;
            if(cup==null&&valid&&ResultSaved)Result=(won?"WIN":"FINISH")+" / +"+RewardCredits.ToString("N0")+" CR";
            if(!ResultSaved)Result="RESULT NOT SAVED - NO CREDITS AWARDED";
            Completed?.Invoke();
        }
    }
}
