using System;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
namespace NeonQuarter.Tests
{
    public sealed class RaceSettlementTests
    {
        private string folder;
        private GameObject root;
        private RaceDirector race;
        private GarageManager garage;
        [SetUp]public void Setup()
        {
            folder=Path.Combine(Path.GetTempPath(),"NeonQuarterSettlement",Guid.NewGuid().ToString("N"));
            garage=new GarageManager(new SaveSystem(folder));root=new GameObject("Isolated settlement test");
            var player=root.AddComponent<CarPhysicsController>();
            var rivalObject=new GameObject("Rival");rivalObject.transform.SetParent(root.transform);
            var rival=rivalObject.AddComponent<CarPhysicsController>();race=root.AddComponent<RaceDirector>();
            race.Configure(player,rival,null,garage);
            typeof(RaceDirector).GetProperty("PlayerTime").SetValue(race,12.5);
            typeof(RaceDirector).GetProperty("RivalTime").SetValue(race,13.0);
        }
        private void Finish(bool valid)=>typeof(RaceDirector).GetMethod("Finish",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(race,new object[]{"TEST RESULT",valid});
        [TearDown]public void Cleanup(){UnityEngine.Object.DestroyImmediate(root);if(Directory.Exists(folder))Directory.Delete(folder,true);}
        [Test]public void CompletionPaysAndEmitsOnlyOnce()
        {
            int events=0;race.Completed+=()=>events++;Finish(true);Finish(true);
            Assert.That(garage.Snapshot.Credits,Is.EqualTo(3500));Assert.That(garage.Snapshot.Races,Is.EqualTo(1));
            Assert.That(events,Is.EqualTo(1));Assert.That(race.RewardCredits,Is.EqualTo(1000));Assert.That(race.ResultSaved,Is.True);
        }
        [Test]public void FailedSaveNeverReportsCreditedReward()
        {
            Directory.CreateDirectory(Path.Combine(folder,"progress.json.tmp"));Finish(true);Finish(true);
            Assert.That(garage.Snapshot.Credits,Is.EqualTo(2500));Assert.That(garage.Snapshot.Races,Is.Zero);
            Assert.That(race.RewardCredits,Is.Zero);Assert.That(race.ResultSaved,Is.False);
        }
        [Test]public void TournamentPaysFinalBonusOnceWithRaceRecord()
        {
            race.ToggleEvent();Assert.That(race.InTournament,Is.True);
            for(int round=1;round<=3;round++)
            {
                typeof(RaceDirector).GetProperty("PlayerTime").SetValue(race,12.5);
                typeof(RaceDirector).GetProperty("RivalTime").SetValue(race,13.0);
                Finish(true);Finish(true);
                Assert.That(race.RewardCredits,Is.EqualTo(round==3?3000:1000));
                if(round<3){Assert.That(race.CanAdvanceRound,Is.True);race.NextRace();}
            }
            Assert.That(garage.Snapshot.Credits,Is.EqualTo(7500));Assert.That(garage.Snapshot.Races,Is.EqualTo(3));
            Assert.That(race.CanAdvanceRound,Is.False);race.NextRace();Assert.That(race.InTournament,Is.False);
        }
        [Test]public void FailedFinalSaveDoesNotPayBonusOrAdvance()
        {
            race.ToggleEvent();
            for(int round=1;round<=3;round++)
            {
                typeof(RaceDirector).GetProperty("PlayerTime").SetValue(race,12.5);
                typeof(RaceDirector).GetProperty("RivalTime").SetValue(race,13.0);
                if(round==3)Directory.CreateDirectory(Path.Combine(folder,"progress.json.tmp"));
                Finish(true);if(round<3)race.NextRace();
            }
            Assert.That(garage.Snapshot.Credits,Is.EqualTo(4500));Assert.That(garage.Snapshot.Races,Is.EqualTo(2));
            Assert.That(race.RewardCredits,Is.Zero);Assert.That(race.CanAdvanceRound,Is.False);Assert.That(race.ResultSaved,Is.False);
        }
        [Test]public void InvalidRunDoesNotPayOrUpdateBestTime()
        {
            Finish(false);Assert.That(garage.Snapshot.Credits,Is.EqualTo(2500));
            Assert.That(garage.Snapshot.BestSeconds,Is.Zero);Assert.That(race.RewardCredits,Is.Zero);
        }
    }
}
