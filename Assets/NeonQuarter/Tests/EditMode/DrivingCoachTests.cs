using NUnit.Framework;
namespace NeonQuarter.Tests
{
    public sealed class DrivingCoachTests
    {
        [TestCase(3599, DrivingCue.RaiseLaunchRpm)]
        [TestCase(3600, DrivingCue.LaunchReady)]
        [TestCase(4600, DrivingCue.LaunchReady)]
        [TestCase(4601, DrivingCue.LowerLaunchRpm)]
        public void StagingGuidanceMatchesLaunchWindow(double rpm, DrivingCue expected)
        {
            foreach(var state in new[]{RaceState.Ready,RaceState.Countdown})
                Assert.That(DrivingCoach.Evaluate(state,false,false,rpm,7800,1,6,false),Is.EqualTo(expected));
        }
        [TestCase(6000, DrivingCue.Accelerate)]
        [TestCase(7000, DrivingCue.ShiftNow)]
        [TestCase(7700, DrivingCue.ShiftLate)]
        public void RacingGuidanceMatchesShiftWindow(double rpm, DrivingCue expected)
        {
            Assert.That(DrivingCoach.Evaluate(RaceState.Racing,false,false,rpm,7800,2,6,false),Is.EqualTo(expected));
        }
        [Test] public void TopGearNeverRequestsAnotherUpshift()
        {
            Assert.That(DrivingCoach.Evaluate(RaceState.Racing,false,false,7900,7800,6,6,false),Is.EqualTo(DrivingCue.TopGear));
        }
        [Test] public void ShiftInProgressTakesPriorityOverTopGear()
        {
            Assert.That(DrivingCoach.Evaluate(RaceState.Racing,false,false,7000,7800,6,6,true),Is.EqualTo(DrivingCue.Shifting));
        }
        [Test] public void PauseGarageAndFinishHideGuidance()
        {
            Assert.That(DrivingCoach.Evaluate(RaceState.Racing,true,false,7000,7800,2,6,false),Is.EqualTo(DrivingCue.Hidden));
            Assert.That(DrivingCoach.Evaluate(RaceState.Ready,false,true,4000,7800,1,6,false),Is.EqualTo(DrivingCue.Hidden));
            Assert.That(DrivingCoach.Evaluate(RaceState.Finished,false,false,7000,7800,2,6,false),Is.EqualTo(DrivingCue.Hidden));
        }
        [Test] public void InvalidTelemetryDoesNotGiveDrivingAdvice()
        {
            Assert.That(DrivingCoach.Evaluate(RaceState.Racing,false,false,double.NaN,7800,2,6,false),Is.EqualTo(DrivingCue.Hidden));
            Assert.That(DrivingCoach.Evaluate(RaceState.Racing,false,false,7000,0,2,6,false),Is.EqualTo(DrivingCue.Hidden));
        }
    }
}
