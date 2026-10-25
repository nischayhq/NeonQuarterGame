using NUnit.Framework;
namespace NeonQuarter.Tests
{
    public sealed class RacePerformanceTests
    {
        [Test] public void CountsUpshiftsWithoutDownshiftsOrRejectedAttempts()
        {
            var s=new RacePerformance();
            s.RecordShift(1,true,true);s.RecordShift(1,true,false);s.RecordShift(-1,true,false);s.RecordShift(1,false,true);
            Assert.That(s.Upshifts,Is.EqualTo(2));Assert.That(s.PerfectUpshifts,Is.EqualTo(1));Assert.That(s.RejectedShifts,Is.EqualTo(1));
        }
        [Test] public void InvalidDirectionIsIgnored()
        {
            var s=new RacePerformance();s.RecordShift(0,false,false);Assert.That(s.RejectedShifts,Is.Zero);
        }
        [Test] public void ResetClearsAllRoundStatistics()
        {
            var s=new RacePerformance();s.RecordShift(1,true,true);s.RecordShift(-1,false,false);s.Reset();
            Assert.That(s.Upshifts,Is.Zero);Assert.That(s.PerfectUpshifts,Is.Zero);Assert.That(s.RejectedShifts,Is.Zero);
        }
        [TestCase(true,false,false,-1,"WAIT FOR GREEN")]
        [TestCase(false,false,true,0,"FINISH THE RUN")]
        [TestCase(false,true,false,.1,"3600-4600")]
        [TestCase(false,true,true,.4,"SOONER")]
        public void AdviceReflectsRunOutcome(bool foul,bool finished,bool launch,double reaction,string expected)
        {
            Assert.That(new RacePerformance().Tip(foul,finished,launch,reaction),Does.Contain(expected));
        }
        [Test] public void ImperfectUpshiftGetsTimingAdvice()
        {
            var s=new RacePerformance();s.RecordShift(1,true,false);
            Assert.That(s.Tip(false,true,true,.1),Does.Contain("84-96%"));
        }
    }
}
