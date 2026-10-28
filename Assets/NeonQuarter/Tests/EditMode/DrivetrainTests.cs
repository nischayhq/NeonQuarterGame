using System;
using NUnit.Framework;
using UnityEngine;
namespace NeonQuarter.Tests
{
    public sealed class DrivetrainTests
    {
        [Test] public void ClutchAboveBitePointDoesNotMoveCar()
        {
            var sim=new DragSimulation(new VehicleSpec());
            for(int i=0;i<100;i++)sim.Step(.01,1,0,.8,1,false,true);
            Assert.That(sim.ClutchEngagement,Is.Zero);
            Assert.That(sim.SpeedMps,Is.Zero);
        }
        [Test] public void PartialClutchTransfersLessLaunchForce()
        {
            var partial=new DragSimulation(new VehicleSpec());
            var full=new DragSimulation(new VehicleSpec());
            for(int i=0;i<200;i++)
            {
                partial.Step(.01,.45,0,1,1,false,false);
                full.Step(.01,.45,0,1,1,false,false);
            }
            partial.Step(.01,.45,0,.5,1,false,true);
            full.Step(.01,.45,0,0,1,false,true);
            Assert.That(partial.SpeedMps,Is.GreaterThan(0).And.LessThan(full.SpeedMps));
        }
        [Test] public void IdleLaunchBogsAndResetClearsLoadState()
        {
            var sim=new DragSimulation(new VehicleSpec());
            sim.Step(.01,1,0,0,1,false,true);
            Assert.That(sim.Bogging,Is.True);
            sim.Reset();
            Assert.That(sim.Bogging,Is.False);
            Assert.That(sim.ClutchEngagement,Is.Zero);
        }
        [Test] public void HighTorqueLaunchProducesWheelSlip()
        {
            var sim=new DragSimulation(new VehicleSpec{PeakTorqueNm=600});
            for(int i=0;i<200;i++)sim.Step(.01,.7,0,1,1,false,false);
            sim.Step(.01,1,0,0,1,false,true);
            Assert.That(sim.WheelSlip,Is.GreaterThan(0));
        }
        [Test] public void NeutralRevvingCannotDriveOrConsumeNos()
        {
            var sim=new DragSimulation(new VehicleSpec());
            for(int i=0;i<500;i++)sim.Step(.01,1,0,0,0,true,true);
            Assert.That(sim.SpeedMps,Is.Zero);
            Assert.That(sim.NosRemaining,Is.EqualTo(sim.Spec.NosSeconds));
            Assert.That(sim.Rpm,Is.GreaterThan(sim.Spec.IdleRpm));
        }
        [Test] public void BurnoutWarmsTiresAndOverheatingLosesGrip()
        {
            var sim=new DragSimulation(new VehicleSpec());
            for(int i=0;i<400;i++)sim.UpdateTires(.01,true);
            double warmGrip=sim.GripMultiplier;
            Assert.That(warmGrip,Is.GreaterThan(1));
            for(int i=0;i<1000;i++)sim.UpdateTires(.01,true);
            Assert.That(sim.TireTemperature,Is.EqualTo(140));
            Assert.That(sim.GripMultiplier,Is.LessThan(warmGrip));
            sim.UpdateTires(.01,false);
            Assert.That(sim.TireTemperature,Is.LessThan(140));
            sim.Reset();Assert.That(sim.TireTemperature,Is.EqualTo(25));
        }
        [Test] public void NeutralBoundariesAndReengagementProtectEngine()
        {
            var go=new GameObject("Neutral test");
            try
            {
                var box=go.AddComponent<GearShiftSystem>();var spec=new VehicleSpec();box.Configure(6);
                Assert.That(box.RequestShift(-1,1,1000,7800,0,spec),Is.True);
                Assert.That(box.Gear,Is.Zero);box.Tick(1);
                Assert.That(box.RequestShift(-1,1,1000,7800,0,spec),Is.False);
                Assert.That(box.RequestShift(1,1,1000,7800,80,spec),Is.False);
                Assert.That(box.RequestShift(1,1,1000,7800,0,spec),Is.True);
                Assert.That(box.Gear,Is.EqualTo(1));
            }
            finally{UnityEngine.Object.DestroyImmediate(go);}
        }
        [Test] public void NoMovementBeforeGreen()
        {
            var sim=new DragSimulation(new VehicleSpec());
            for(int i=0;i<500;i++)sim.Step(.01,1,0,0,1,true,false);
            Assert.That(sim.DistanceM,Is.Zero);Assert.That(sim.NosRemaining,Is.EqualTo(sim.Spec.NosSeconds));
        }
        [Test] public void LaunchWindowIsRecognized()
        {
            var sim=new DragSimulation(new VehicleSpec());
            for(int i=0;i<200;i++)sim.Step(.01,.45,0,1,1,false,false);
            sim.Step(.01,.45,0,0,1,false,true);Assert.That(sim.PerfectLaunch,Is.True);
        }
        [Test] public void NosCannotBeConsumedWithClutchIn()
        {
            var sim=new DragSimulation(new VehicleSpec());
            for(int i=0;i<1000;i++)sim.Step(.01,1,0,1,1,true,true);
            Assert.That(sim.NosRemaining,Is.EqualTo(sim.Spec.NosSeconds));
        }
        [Test] public void NosIsBoundedAndDepletes()
        {
            var sim=new DragSimulation(new VehicleSpec());
            for(int i=0;i<3000;i++)sim.Step(.01,1,0,0,1,true,true);
            Assert.That(sim.NosRemaining,Is.InRange(0,.001));
            Assert.That(sim.SpeedMps,Is.GreaterThan(0));
        }
        [Test] public void BrakeNeverReversesCar()
        {
            var sim=new DragSimulation(new VehicleSpec());
            for(int i=0;i<500;i++)sim.Step(.01,1,0,0,1,false,true);
            for(int i=0;i<2000;i++)sim.Step(.01,0,1,0,1,false,true);
            Assert.That(sim.SpeedMps,Is.Zero);
        }
        [Test] public void DifferentFixedStepsStayClose()
        {
            var a=new DragSimulation(new VehicleSpec());var b=new DragSimulation(new VehicleSpec());
            for(int i=0;i<1000;i++)a.Step(.01,1,0,0,1,false,true);
            for(int i=0;i<2000;i++)b.Step(.005,1,0,0,1,false,true);
            Assert.That(a.DistanceM,Is.EqualTo(b.DistanceM).Within(1.5));
        }
        [Test] public void NanInputCannotPoisonState()
        {
            var sim=new DragSimulation(new VehicleSpec());sim.Step(.01,double.NaN,double.NaN,double.NaN,1,true,true);
            Assert.That(double.IsNaN(sim.Rpm),Is.False);Assert.That(sim.DistanceM,Is.Zero);
        }
        [Test] public void InvalidStepAndGearAreRejected()
        {
            var sim=new DragSimulation(new VehicleSpec());
            Assert.Throws<ArgumentOutOfRangeException>(()=>sim.Step(.1,1,0,0,1,false,true));
            Assert.Throws<ArgumentOutOfRangeException>(()=>sim.Step(.01,1,0,0,7,false,true));
        }
        [Test] public void TransmissionRequiresClutchAndRejectsOverRev()
        {
            var go=new GameObject("Transmission test");
            try
            {
                var gear=go.AddComponent<GearShiftSystem>();var spec=new VehicleSpec();gear.Configure(6);
                Assert.That(gear.RequestShift(1,0,7000,7800,15,spec),Is.False);
                Assert.That(gear.RequestShift(1,1,7000,7800,15,spec),Is.True);
                gear.Tick(1);
                Assert.That(gear.RequestShift(-1,1,7000,7800,80,spec),Is.False);
            }
            finally{UnityEngine.Object.DestroyImmediate(go);}
        }
        [Test] public void AutomaticDriverCompletesQuarterMile()
        {
            var sim=new DragSimulation(new VehicleSpec());int gear=1;
            for(int i=0;i<4500 && sim.DistanceM<RaceDirector.TrackMeters;i++)
            {
                if(sim.Rpm>sim.Spec.RedlineRpm*.89 && gear<6)gear++;
                sim.Step(.01,1,0,0,gear,true,true);
            }
            Assert.That(sim.DistanceM,Is.GreaterThanOrEqualTo(RaceDirector.TrackMeters));
        }
    }
}
