using NUnit.Framework;
namespace NeonQuarter.Tests
{
    public sealed class RaceSignalTests
    {
        [Test]public void ReadyHasNoActiveRaceLights()
        {for(int i=0;i<5;i++)Assert.That(RaceSignals.Lit(i,RaceState.Ready,3,false),Is.False);}
        [Test]public void AmberLightsFollowCountdownBoundaries()
        {
            Assert.That(RaceSignals.Lit(0,RaceState.Countdown,3,false),Is.True);
            Assert.That(RaceSignals.Lit(1,RaceState.Countdown,2.01f,false),Is.False);
            Assert.That(RaceSignals.Lit(1,RaceState.Countdown,2,false),Is.True);
            Assert.That(RaceSignals.Lit(2,RaceState.Countdown,1.01f,false),Is.False);
            Assert.That(RaceSignals.Lit(2,RaceState.Countdown,1,false),Is.True);
            Assert.That(RaceSignals.Lit(3,RaceState.Countdown,0,false),Is.False);
        }
        [Test]public void GreenRequiresRacingState()
        {
            Assert.That(RaceSignals.Lit(3,RaceState.Racing,0,false),Is.True);
            Assert.That(RaceSignals.Lit(0,RaceState.Racing,0,false),Is.False);
            Assert.That(RaceSignals.Lit(3,RaceState.Finished,0,false),Is.False);
        }
        [Test]public void FalseStartSuppressesAllExceptRed()
        {
            for(int i=0;i<4;i++)Assert.That(RaceSignals.Lit(i,RaceState.Countdown,.5f,true),Is.False);
            Assert.That(RaceSignals.Lit(4,RaceState.Countdown,.5f,true),Is.True);
        }
    }
}
