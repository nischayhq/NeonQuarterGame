using System;
using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace NeonQuarter.Tests
{
    public sealed class GarageInventoryTests
    {
        private string directory;
        private GameObject root;
        private GarageArtwork artwork;
        private GarageWorkbench workbench;
        private GarageManager garage;
        private int changes;

        [UnitySetUp] public IEnumerator Setup()
        {
            directory=Path.Combine(Path.GetTempPath(),"NeonQuarterInventoryTests",Guid.NewGuid().ToString("N"));
            var save=new SaveSystem(directory);
            var data=new ProgressData{Credits=5000,OwnedCars=3,EngineLevel=2,FinalDrive=4.7};
            data.Builds[1].TireLevel=3;
            data.Builds[1].WheelStyle=1;data.Builds[1].OwnedWheels=3;
            save.Save(data);
            garage=new GarageManager(save);
            root=new GameObject("Inventory test canvas",typeof(RectTransform),typeof(Canvas));
            root.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
            artwork=new GarageArtwork();
            workbench=root.AddComponent<GarageWorkbench>();
            changes=0;workbench.Configure(root.transform,garage,()=>changes++,artwork);
            workbench.Open(5);
            yield return null;
        }

        [UnityTearDown] public IEnumerator Cleanup()
        {
            if(root!=null)UnityEngine.Object.Destroy(root);
            yield return null;
            artwork?.Dispose();
            if(directory!=null&&Directory.Exists(directory))Directory.Delete(directory,true);
            yield return null;
        }

        private Button Selection(int car)
        {
            return Array.Find(root.GetComponentsInChildren<Button>(),b=>b.name=="Select owned car "+car);
        }

        [UnityTest] public IEnumerator InventoryShowsOwnedBuildsAndSelectionPersistsWithoutCharge()
        {
            Assert.That(Selection(0),Is.Not.Null);
            Assert.That(Selection(0).interactable,Is.False);
            Assert.That(Selection(1).interactable,Is.True);
            Assert.That(Selection(2),Is.Null,"Unowned cars belong in the dealer");
            var labels=root.GetComponentsInChildren<Text>();
            Assert.That(Array.Exists(labels,t=>t.text.Contains("FINAL DRIVE "+4.7.ToString("0.00"))),Is.True);
            Assert.That(Array.Exists(labels,t=>t.text.Contains("TYRES 3/5")&&t.text.Contains("WHEELS: SILVER")),Is.True);
            foreach(var image in root.GetComponentsInChildren<Image>())
                if(image.name=="Saved car appearance")
                {Assert.That(image.sprite,Is.Not.Null);Assert.That(image.raycastTarget,Is.False);}
            Selection(1).onClick.Invoke();
            yield return null;
            Assert.That(changes,Is.EqualTo(1));
            Assert.That(garage.Snapshot.CarIndex,Is.EqualTo(1));
            Assert.That(garage.Snapshot.Credits,Is.EqualTo(5000));
            Assert.That(garage.Level(UpgradePart.Engine),Is.Zero);
            Assert.That(garage.Level(UpgradePart.Tires),Is.EqualTo(3));
            Assert.That(Selection(1).interactable,Is.False);
            var reloaded=new GarageManager(new SaveSystem(directory));
            Assert.That(reloaded.Snapshot.CarIndex,Is.EqualTo(1));
            Assert.That(reloaded.Snapshot.Builds[0].EngineLevel,Is.EqualTo(2));
            Assert.That(reloaded.Snapshot.Builds[0].FinalDrive,Is.EqualTo(4.7));
            workbench.Close();workbench.Open(5);workbench.Open(5);
            yield return null;
            Assert.That(Array.FindAll(root.GetComponentsInChildren<Button>(),
                b=>b.name.StartsWith("Select owned car ")).Length,Is.EqualTo(2));
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest] public IEnumerator FailedSelectionKeepsPreviousCarAndBuild()
        {
            Directory.CreateDirectory(Path.Combine(directory,"progress.json.tmp"));
            Selection(1).onClick.Invoke();
            yield return null;
            Assert.That(changes,Is.Zero);
            Assert.That(garage.Snapshot.CarIndex,Is.Zero);
            Assert.That(garage.Level(UpgradePart.Engine),Is.EqualTo(2));
            Assert.That(garage.Snapshot.Credits,Is.EqualTo(5000));
            Assert.That(Selection(0).interactable,Is.False);
            Assert.That(garage.LastError,Is.Not.Null);
            Assert.That(Array.Exists(root.GetComponentsInChildren<Text>(),
                t=>t.text==garage.LastError),Is.True);
            Assert.That(new SaveSystem(directory).Load().CarIndex,Is.Zero);
            LogAssert.NoUnexpectedReceived();
        }
    }
}
