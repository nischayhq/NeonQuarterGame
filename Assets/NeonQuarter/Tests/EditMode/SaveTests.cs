using System;
using System.IO;
using NUnit.Framework;
namespace NeonQuarter.Tests
{
    public sealed class SaveTests
    {
        private string dir;
        [SetUp]public void Setup()=>dir=Path.Combine(Path.GetTempPath(),"NeonQuarterTests",Guid.NewGuid().ToString("N"));
        [TearDown]public void Cleanup(){if(Directory.Exists(dir))Directory.Delete(dir,true);}
        [Test]public void NewProfileAndRoundtrip()
        {
            var system=new SaveSystem(dir);var data=system.Load();Assert.That(data.Credits,Is.EqualTo(2500));
            data.Credits=1234;system.Save(data);Assert.That(system.Load().Credits,Is.EqualTo(1234));
        }
        [Test]public void CorruptPrimaryRecoversBackup()
        {
            var system=new SaveSystem(dir);system.Save(new ProgressData{Credits=900});system.Save(new ProgressData{Credits=500});
            File.WriteAllText(Path.Combine(dir,"progress.json"),"broken");
            Assert.That(system.Load().Credits,Is.EqualTo(900));Assert.That(system.LastWarning,Is.Not.Null);
        }
        [Test]public void FutureSaveIsNeverOverwritten()
        {
            Directory.CreateDirectory(dir);File.WriteAllText(Path.Combine(dir,"progress.json"),"{\"SchemaVersion\":99}");
            Assert.Throws<NotSupportedException>(()=>new SaveSystem(dir).Load());
        }
        [Test]public void AllCorruptFilesBlockFreshProfile()
        {
            Directory.CreateDirectory(dir);File.WriteAllText(Path.Combine(dir,"progress.json"),"broken");
            Assert.Throws<InvalidDataException>(()=>new SaveSystem(dir).Load());
        }
        [Test]public void InvalidCreditBalanceRejected()
        {Assert.Throws<InvalidOperationException>(()=>new SaveSystem(dir).Save(new ProgressData{Credits=-1}));}
        [Test]public void UpgradePurchaseIsPersistentAndCannotOverspend()
        {
            var save=new SaveSystem(dir);save.Save(new ProgressData{Credits=700});var garage=new GarageManager(save);
            Assert.That(garage.Buy(UpgradePart.Engine),Is.True);Assert.That(garage.Snapshot.Credits,Is.EqualTo(50));
            Assert.That(garage.Buy(UpgradePart.Engine),Is.False);Assert.That(new GarageManager(save).Level(UpgradePart.Engine),Is.EqualTo(1));
        }
        [Test]public void LegacyGarageMigrationPreservesProgressAndCars()
        {
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir,"progress.json"),"{\"SchemaVersion\":1,\"Credits\":1400,\"CarIndex\":2,\"EngineLevel\":1,\"TireLevel\":3,\"Races\":4,\"Wins\":2}");
            var data=new SaveSystem(dir).Load();Assert.That(data.SchemaVersion,Is.EqualTo(3));
            Assert.That(data.OwnedCars,Is.EqualTo(7));Assert.That(data.Credits,Is.EqualTo(1400));
            Assert.That(data.CarIndex,Is.EqualTo(2));Assert.That(data.TireLevel,Is.EqualTo(3));
            Assert.That(data.Races,Is.EqualTo(4));Assert.That(data.Wins,Is.EqualTo(2));
        }
        [Test]public void CarPurchaseDeductsOnceAndSurvivesReload()
        {
            var save=new SaveSystem(dir);save.Save(new ProgressData{Credits=7000});var garage=new GarageManager(save);
            Assert.That(garage.SelectCar(1),Is.False);Assert.That(garage.BuyCar(1),Is.True);
            Assert.That(garage.Snapshot.Credits,Is.EqualTo(1000));Assert.That(garage.BuyCar(1),Is.False);
            Assert.That(garage.BuyCar(2),Is.False);Assert.That(garage.Snapshot.Credits,Is.EqualTo(1000));
            var reload=new GarageManager(save);Assert.That(reload.OwnsCar(1),Is.True);Assert.That(reload.Snapshot.CarIndex,Is.EqualTo(1));
        }
        [Test]public void TuneDraftIsIsolatedAndInvalidTuneCannotReplaceSave()
        {
            var save=new SaveSystem(dir);var garage=new GarageManager(save);var draft=garage.Snapshot;
            draft.GearRatios[0]=4;Assert.That(garage.Snapshot.GearRatios[0],Is.EqualTo(3.25));
            Assert.That(garage.SetTune(4.5,draft.GearRatios),Is.True);draft.GearRatios[0]=1;
            Assert.That(garage.SetTune(4.5,draft.GearRatios),Is.False);
            Assert.That(new GarageManager(save).BuildSpec().Ratios[0],Is.EqualTo(4));
            Assert.That(garage.SetTune(double.NaN,new VehicleSpec().Ratios),Is.False);
        }
        [Test]public void FailedPurchaseSaveDoesNotSpendCreditsOrGrantCar()
        {
            var save=new SaveSystem(dir);save.Save(new ProgressData{Credits=7000});var garage=new GarageManager(save);
            Directory.CreateDirectory(Path.Combine(dir,"progress.json.tmp"));
            Assert.That(garage.BuyCar(1),Is.False);Assert.That(garage.OwnsCar(1),Is.False);
            Assert.That(garage.Snapshot.Credits,Is.EqualTo(7000));
        }
        [Test]public void BuildsAndTunesRemainIndependentAfterReload()
        {
            var save=new SaveSystem(dir);save.Save(new ProgressData{Credits=20000});var garage=new GarageManager(save);
            Assert.That(garage.Buy(UpgradePart.Engine),Is.True);
            Assert.That(garage.SetTune(4.8,new[]{3.8,2.2,1.6,1.2,.95,.7}),Is.True);
            Assert.That(garage.BuyCar(1),Is.True);
            Assert.That(garage.Level(UpgradePart.Engine),Is.Zero);Assert.That(garage.BuildSpec().FinalDrive,Is.EqualTo(4.1));
            Assert.That(garage.Buy(UpgradePart.Tires),Is.True);garage.SelectCar(0);
            Assert.That(garage.Level(UpgradePart.Engine),Is.EqualTo(1));Assert.That(garage.Level(UpgradePart.Tires),Is.Zero);
            Assert.That(new GarageManager(save).BuildSpec().FinalDrive,Is.EqualTo(4.8));
        }
        [Test]public void CosmeticsAreOwnedPerCarAndChargedOnlyOnce()
        {
            var save=new SaveSystem(dir);save.Save(new ProgressData{Credits=20000});var garage=new GarageManager(save);
            Assert.That(garage.EquipCosmetic(true,2),Is.True);int balance=garage.Snapshot.Credits;
            garage.EquipCosmetic(true,0);garage.EquipCosmetic(true,2);Assert.That(garage.Snapshot.Credits,Is.EqualTo(balance));
            garage.BuyCar(1);Assert.That(garage.CurrentBuild.WheelStyle,Is.Zero);
            garage.SelectCar(0);Assert.That(garage.CurrentBuild.WheelStyle,Is.EqualTo(2));
            var snapshot=garage.Snapshot;snapshot.Builds[0].GearRatios[0]=99;
            Assert.That(garage.Snapshot.Builds[0].GearRatios[0],Is.Not.EqualTo(99));
        }
        [Test]public void VersionTwoMigrationClonesLegacyBuildOnlyIntoOwnedCars()
        {
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir,"progress.json"),"{\"SchemaVersion\":2,\"OwnedCars\":3,\"EngineLevel\":2,\"FinalDrive\":4.6}");
            var data=new SaveSystem(dir).Load();Assert.That(data.Builds[0].EngineLevel,Is.EqualTo(2));
            Assert.That(data.Builds[1].FinalDrive,Is.EqualTo(4.6));Assert.That(data.Builds[2].EngineLevel,Is.Zero);
            data.Builds[0].GearRatios[0]=4;Assert.That(data.Builds[1].GearRatios[0],Is.EqualTo(3.25));
        }
        [Test]public void FailedCosmeticSaveDoesNotGrantOrCharge()
        {
            var save=new SaveSystem(dir);save.Save(new ProgressData{Credits=2000});var garage=new GarageManager(save);
            Directory.CreateDirectory(Path.Combine(dir,"progress.json.tmp"));
            Assert.That(garage.EquipCosmetic(false,1),Is.False);
            Assert.That(garage.CurrentBuild.OwnedKits,Is.EqualTo(1));Assert.That(garage.Snapshot.Credits,Is.EqualTo(2000));
        }
        [Test]public void MigrationKeepsPermanentLegacyBackupAcrossFurtherSaves()
        {
            Directory.CreateDirectory(dir);string legacy="{\"SchemaVersion\":2,\"Credits\":1400}";
            File.WriteAllText(Path.Combine(dir,"progress.json"),legacy);var save=new SaveSystem(dir);var data=save.Load();
            save.Save(data);data.Credits=1000;save.Save(data);
            Assert.That(File.ReadAllText(Path.Combine(dir,"progress.json.pre-v3.bak")),Is.EqualTo(legacy));
        }
        [Test]public void AudioLevelsPersistIndependentlyAndMutePreservesThem()
        {
            var save=new SaveSystem(dir);var garage=new GarageManager(save);
            Assert.That(garage.SetAudioLevels(.2f,.8f),Is.True);garage.SetAudio(true);
            Assert.That(garage.MusicVolume,Is.Zero);Assert.That(garage.SfxVolume,Is.Zero);
            var reload=new GarageManager(save);Assert.That(reload.Snapshot.MusicLevel,Is.EqualTo(.2f));
            Assert.That(reload.Snapshot.SfxLevel,Is.EqualTo(.8f));reload.SetAudio(false);
            Assert.That(reload.MusicVolume,Is.EqualTo(.13f).Within(.0001));Assert.That(reload.SfxVolume,Is.EqualTo(.52f).Within(.0001));
        }
        [Test]public void InvalidAudioLevelsCannotBeSaved()
        {
            var garage=new GarageManager(new SaveSystem(dir));Assert.That(garage.SetAudioLevels(float.NaN,.5f),Is.False);
            Assert.That(garage.SetAudioLevels(.5f,2),Is.False);Assert.That(garage.Snapshot.MusicLevel,Is.EqualTo(1));
        }
        [Test]public void FailedAudioSaveKeepsPriorSettings()
        {
            var save=new SaveSystem(dir);save.Save(new ProgressData());var garage=new GarageManager(save);
            Directory.CreateDirectory(Path.Combine(dir,"progress.json.tmp"));Assert.That(garage.SetAudioLevels(.2f,.4f),Is.False);
            Assert.That(garage.Snapshot.MusicLevel,Is.EqualTo(1));Assert.That(garage.Snapshot.SfxLevel,Is.EqualTo(1));
        }
        [Test]public void LegacySaveGetsAudioDefaultsWithoutChangingMute()
        {
            Directory.CreateDirectory(dir);File.WriteAllText(Path.Combine(dir,"progress.json"),"{\"SchemaVersion\":3,\"Volume\":0}");
            var data=new SaveSystem(dir).Load();Assert.That(data.MusicLevel,Is.EqualTo(1));Assert.That(data.SfxLevel,Is.EqualTo(1));Assert.That(data.Volume,Is.Zero);
        }
        [Test]public void MissingFieldsKeepSafeDefaults()
        {
            Directory.CreateDirectory(dir);File.WriteAllText(Path.Combine(dir,"progress.json"),"{\"Credits\":123}");
            Assert.That(new SaveSystem(dir).Load().Volume,Is.EqualTo(.65f));
        }
    }
}
