using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
namespace NeonQuarter.Tests
{
    public sealed class BootTests
    {
        private GameObject root;
        [UnitySetUp] public IEnumerator Setup()
        {
            root = new GameObject("Test composition root"); root.AddComponent<GameBootstrap>();
            yield return null; yield return null;
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {
            Object.Destroy(root); yield return null;
        }
        [UnityTest] public IEnumerator BootsWithPlayerRivalAndHud()
        {
            var director=root.GetComponent<RaceDirector>(); Assert.That(director,Is.Not.Null);
            Assert.That(director.Player.Simulation,Is.Not.Null); Assert.That(director.Rival.Simulation,Is.Not.Null);
            Assert.That(root.GetComponentInChildren<GameHud>(),Is.Not.Null);
            Assert.That(director.State,Is.EqualTo(RaceState.Ready));
            yield return null; LogAssert.NoUnexpectedReceived();
        }
        [UnityTest] public IEnumerator ArtworkImportsAndGarageOpensOntoRace()
        {
            foreach(var name in new[]{"coupe","muscle","hatch","workshop","sunset","white","finish"})
            {
                var sprite=Resources.Load<Sprite>("Art/"+name);
                Assert.That(sprite,Is.Not.Null,"Missing sprite "+name);
                Assert.That(sprite.texture.filterMode,Is.EqualTo(FilterMode.Point));
            }
            Assert.That(Resources.Load<AudioClip>("Audio/afterhours"),Is.Not.Null);
            var director=root.GetComponent<RaceDirector>();
            var world=root.GetComponentInChildren<PixelWorld>(true);
            Assert.That(director.Paused,Is.True);
            Assert.That(world.gameObject.activeSelf,Is.False);
            root.GetComponentInChildren<GameHud>().SendMessage("ToggleGarage",false);
            yield return null;
            Assert.That(director.Paused,Is.False);
            Assert.That(world.gameObject.activeSelf,Is.True);
            Assert.That(world.GetComponentsInChildren<SpriteRenderer>().Length,Is.GreaterThan(3));
            LogAssert.NoUnexpectedReceived();
        }
        [UnityTest] public IEnumerator PauseFreezesCountdownAndResetRestoresReady()
        {
            root.GetComponentInChildren<GameHud>().SendMessage("ToggleGarage",false);
            var director=root.GetComponent<RaceDirector>(); director.StartRace();director.SetPaused(true);
            float countdown=director.Countdown;yield return new WaitForSeconds(.05f);
            Assert.That(director.Countdown,Is.EqualTo(countdown));director.ResetRace();
            Assert.That(director.State,Is.EqualTo(RaceState.Ready));Assert.That(director.Player.Simulation.DistanceM,Is.Zero);
        }
    }
}
