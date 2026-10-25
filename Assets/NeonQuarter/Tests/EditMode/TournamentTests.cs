using NUnit.Framework;
namespace NeonQuarter.Tests
{
    public sealed class TournamentTests
    {
        [Test]public void CannotSkipUnplayedRound()
        {var cup=new TournamentRun();Assert.That(cup.Advance(),Is.False);Assert.That(cup.Round,Is.EqualTo(1));}
        [Test]public void ThreeSavedWinsProduceChampionWithFinalOnlyBonus()
        {
            var cup=new TournamentRun();Assert.That(cup.BonusFor(true),Is.Zero);
            cup.Settle(true,true);Assert.That(cup.Advance(),Is.True);Assert.That(cup.Round,Is.EqualTo(2));
            Assert.That(cup.BonusFor(true),Is.Zero);cup.Settle(true,true);cup.Advance();
            Assert.That(cup.BonusFor(true),Is.EqualTo(2000));cup.Settle(true,true);
            Assert.That(cup.Champion,Is.True);Assert.That(cup.Advance(),Is.False);Assert.That(cup.BonusFor(true),Is.Zero);
        }
        [Test]public void LossEndsCupWithoutAdvancement()
        {var cup=new TournamentRun();cup.Settle(false,true);Assert.That(cup.Ended,Is.True);Assert.That(cup.Advance(),Is.False);Assert.That(cup.Champion,Is.False);}
        [Test]public void FailedSaveCannotAdvanceOrBecomeChampion()
        {
            var cup=new TournamentRun();cup.Settle(true,true);cup.Advance();cup.Settle(true,true);cup.Advance();
            cup.Settle(true,false);Assert.That(cup.Champion,Is.False);Assert.That(cup.Ended,Is.True);Assert.That(cup.Advance(),Is.False);
        }
        [Test]public void DuplicateSettlementCannotChangeResult()
        {var cup=new TournamentRun();cup.Settle(false,true);Assert.That(cup.Settle(true,true),Is.False);Assert.That(cup.Champion,Is.False);}
        [Test]public void RivalsIncreasePowerToWeightAcrossRounds()
        {
            var cup=new TournamentRun();double previous=0;
            for(int i=0;i<3;i++)
            {
                var spec=cup.RivalSpec();Assert.DoesNotThrow(()=>spec.Validate());double performance=spec.PeakTorqueNm/spec.MassKg;
                Assert.That(performance,Is.GreaterThan(previous));previous=performance;cup.Settle(true,true);cup.Advance();
            }
        }
    }
}
