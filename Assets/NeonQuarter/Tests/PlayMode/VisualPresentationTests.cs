using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace NeonQuarter.Tests
{
    public sealed class VisualPresentationTests
    {
        private GameObject root;
        [UnitySetUp] public IEnumerator Setup()
        {
            root=new GameObject("Visual test root");root.AddComponent<GameBootstrap>();
            yield return null;yield return null;
        }
        [UnityTearDown] public IEnumerator Cleanup(){Object.Destroy(root);yield return null;}

        [UnityTest] public IEnumerator PartsCatalogHasNineVisibleNonBlockingArtworks()
        {
            var bench=root.GetComponentInChildren<GarageWorkbench>(true);
            Assert.That(bench,Is.Not.Null);bench.Open(3);yield return null;
            int count=0;
            foreach(var image in root.GetComponentsInChildren<Image>())
            {
                if(!image.name.StartsWith("Part artwork")||image.GetComponentInParent<Button>()==null)continue;
                Assert.That(image.sprite,Is.Not.Null);Assert.That(image.raycastTarget,Is.False);
                Assert.That(image.preserveAspect,Is.True);count++;
            }
            // Nine catalog images plus the three garage shortcuts behind the modal.
            Assert.That(count,Is.EqualTo(12));
            foreach(var graphic in root.GetComponentsInChildren<Graphic>(true))
                Assert.That(graphic.GetComponents<Graphic>().Length,Is.EqualTo(1),graphic.name);
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest] public IEnumerator WheelsHaveConcentricCircularLayersAndStayStillWhenPaused()
        {
            var hud=root.GetComponentInChildren<GameHud>();hud.SendMessage("ToggleGarage",false);
            yield return null;
            var world=root.GetComponentInChildren<PixelWorld>();int count=0;
            foreach(var renderer in world.GetComponentsInChildren<SpriteRenderer>())
            {
                if(!renderer.name.StartsWith("Circular tyre"))continue;
                string suffix=renderer.name.Substring("Circular tyre".Length);
                var rim=renderer.transform.parent.Find("Animated rim"+suffix);
                Assert.That(rim,Is.Not.Null);
                Assert.That(rim.localPosition,Is.EqualTo(renderer.transform.localPosition));
                Assert.That(renderer.bounds.size.x,Is.EqualTo(renderer.bounds.size.y).Within(.001f));
                Assert.That(renderer.sprite.bounds.center.sqrMagnitude,Is.LessThan(.00001f));count++;
            }
            Assert.That(count,Is.EqualTo(4));
            var director=root.GetComponent<RaceDirector>();director.SetPaused(true);
            var first=world.transform.Find("Player car/Animated rim 0");var rotation=first.localRotation;
            yield return new WaitForSeconds(.06f);
            Assert.That(first.localRotation,Is.EqualTo(rotation));LogAssert.NoUnexpectedReceived();
        }
        [UnityTest] public IEnumerator CustomControlsAndDynoProduceRenderedMeshes()
        {
            root.GetComponentInChildren<GameHud>().SendMessage("ToggleGarage",false);
            yield return null;
            Canvas.ForceUpdateCanvases();
            var dials=root.GetComponentsInChildren<CockpitDial>();
            Assert.That(dials.Length,Is.EqualTo(2));
            foreach(var dial in dials)AssertRendered(dial);
            var glyphs=root.GetComponentsInChildren<ControlGlyph>();
            Assert.That(glyphs.Length,Is.EqualTo(5));
            foreach(var glyph in glyphs)AssertRendered(glyph);
            root.GetComponentInChildren<GameHud>().SendMessage("ToggleGarage",true);
            root.GetComponentInChildren<GarageWorkbench>().Open(2);
            yield return null;
            Canvas.ForceUpdateCanvases();
            var graph=root.GetComponentInChildren<DynoGraph>();
            Assert.That(graph,Is.Not.Null);AssertRendered(graph);
            LogAssert.NoUnexpectedReceived();
        }
        [UnityTest] public IEnumerator AsphaltMovesWithDistanceAndCoversViewportAcrossWraps()
        {
            root.GetComponentInChildren<GameHud>().SendMessage("ToggleGarage",false);
            yield return null;
            var world=root.GetComponentInChildren<PixelWorld>();
            var render=typeof(PixelWorld).GetMethod("RenderRoad",
                System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
            Assert.That(render,Is.Not.Null);
            var tiles=new SpriteRenderer[3];
            for(int i=0;i<tiles.Length;i++)
            {
                var child=world.transform.Find("Scrolling road "+i);
                Assert.That(child,Is.Not.Null);
                tiles[i]=child.GetComponent<SpriteRenderer>();
                Assert.That(tiles[i].sortingOrder,Is.GreaterThan(-20));
            }
            render.Invoke(world,new object[]{12f,0d});
            float initial=tiles[1].transform.position.x;
            render.Invoke(world,new object[]{12f,10d});
            Assert.That(tiles[1].transform.position.x,Is.EqualTo(initial-2.8f).Within(.001f));
            // Same distance (stationary/paused), full wrap, reset and wide aspect coverage.
            foreach(float halfWidth in new[]{8f,12f,20f})
            foreach(double distance in new[]{10d,10d,85.713d,85.716d,402.336d,0d})
            {
                render.Invoke(world,new object[]{halfWidth,distance});
                Assert.That(tiles[0].bounds.min.x,Is.LessThanOrEqualTo(-halfWidth));
                Assert.That(tiles[2].bounds.max.x,Is.GreaterThanOrEqualTo(halfWidth-.001f));
                for(int i=1;i<tiles.Length;i++)
                {
                    Assert.That(tiles[i].bounds.min.x,Is.EqualTo(tiles[i-1].bounds.max.x).Within(.001f));
                    Assert.That(tiles[i].flipX,Is.Not.EqualTo(tiles[i-1].flipX));
                }
                var before=tiles[1].transform.position;
                render.Invoke(world,new object[]{halfWidth,distance});
                Assert.That(tiles[1].transform.position,Is.EqualTo(before));
            }
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest] public IEnumerator BrakeIsAnalogAndPauseAndRetryReleasePedals()
        {
            root.GetComponentInChildren<GameHud>().SendMessage("ToggleGarage",false);
            yield return null;
            Canvas.ForceUpdateCanvases();
            var pedals=root.GetComponentsInChildren<AnalogPedal>();
            Assert.That(pedals.Length,Is.EqualTo(3));
            var brake=System.Array.Find(pedals,p=>p.name=="BRAKE");
            Assert.That(brake,Is.Not.Null);
            var events=UnityEngine.EventSystems.EventSystem.current;
            var rect=(RectTransform)brake.transform;
            var center=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center));
            var data=new UnityEngine.EventSystems.PointerEventData(events){pointerId=11,position=center};
            brake.OnPointerDown(data);
            yield return null;
            var input=root.GetComponent<GameInput>();
            Assert.That(input.Brake,Is.GreaterThan(.9f));
            data.position=RectTransformUtility.WorldToScreenPoint(null,
                rect.TransformPoint(rect.rect.center-Vector2.up*rect.rect.height*.5f));
            brake.OnDrag(data);
            yield return null;
            Assert.That(input.Brake,Is.GreaterThan(.1f).And.LessThan(.9f));
            brake.OnPointerUp(new UnityEngine.EventSystems.PointerEventData(events){pointerId=12});
            Assert.That(brake.Value,Is.GreaterThan(0),"Another finger must not release this pedal");
            var director=root.GetComponent<RaceDirector>();
            director.SetPaused(true);
            Assert.That(brake.Value,Is.Zero);
            yield return null;
            Assert.That(input.Brake,Is.Zero);
            director.SetPaused(false);
            yield return null;
            data.position=center;brake.OnPointerDown(data);
            yield return null;
            director.ResetRace();
            Assert.That(brake.Value,Is.Zero);
            yield return null;
            Assert.That(input.Brake,Is.Zero);
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest] public IEnumerator DrivingModeChangesAreBlockedDuringPauseAndCountdown()
        {
            root.GetComponentInChildren<GameHud>().SendMessage("ToggleGarage",false);
            yield return null;
            var director=root.GetComponent<RaceDirector>();
            Assert.That(director.Mode,Is.EqualTo(DrivingMode.Expert));
            director.CycleDrivingMode();
            Assert.That(director.Mode,Is.EqualTo(DrivingMode.Beginner));
            director.SetPaused(true);director.CycleDrivingMode();
            Assert.That(director.Mode,Is.EqualTo(DrivingMode.Beginner));
            director.SetPaused(false);director.CycleDrivingMode();
            Assert.That(director.Mode,Is.EqualTo(DrivingMode.Amateur));
            director.StartRace();director.CycleDrivingMode();
            Assert.That(director.Mode,Is.EqualTo(DrivingMode.Amateur));
            director.ResetRace();
            Assert.That(director.Mode,Is.EqualTo(DrivingMode.Amateur));
            LogAssert.NoUnexpectedReceived();
        }
        [UnityTest] public IEnumerator PracticeRetriesWithoutChangingCareerOrAwardingCredits()
        {
            root.GetComponentInChildren<GameHud>().SendMessage("ToggleGarage",false);
            yield return null;
            var director=root.GetComponent<RaceDirector>();
            director.ToggleEvent();Assert.That(director.InTournament,Is.True);
            director.ToggleEvent();Assert.That(director.IsPractice,Is.True);
            Assert.That(director.InTournament,Is.False);
            director.SetPaused(true);director.ToggleEvent();
            Assert.That(director.IsPractice,Is.True);
            director.SetPaused(false);director.StartRace();director.ToggleEvent();
            Assert.That(director.IsPractice,Is.True);

            var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
            var garage=(GarageManager)typeof(RaceDirector).GetField("garage",flags).GetValue(director);
            var before=garage.Snapshot;
            var finish=typeof(RaceDirector).GetMethod("Finish",flags);
            int completions=0;director.Completed+=()=>completions++;
            // Drive settlement directly; this case tests persistence isolation, not physics.
            typeof(RaceDirector).GetProperty("PlayerTime").SetValue(director,15d);
            typeof(RaceDirector).GetProperty("RivalTime").SetValue(director,16d);
            finish.Invoke(director,new object[]{"WIN",true});
            finish.Invoke(director,new object[]{"WIN",true});
            Assert.That(completions,Is.EqualTo(1));
            Assert.That(director.RewardCredits,Is.Zero);
            Assert.That(director.ResultSaved,Is.False);
            yield return null;
            var labels=root.GetComponentsInChildren<Text>();
            Assert.That(System.Array.Exists(labels,t=>t.text=="PRACTICE AGAIN"),Is.True);
            Assert.That(System.Array.Exists(labels,t=>t.text=="PRACTICE / CAREER STATS UNCHANGED"),Is.True);
            director.NextRace();
            Assert.That(director.IsPractice,Is.True);
            Assert.That(director.State,Is.EqualTo(RaceState.Ready));
            finish.Invoke(director,new object[]{"FALSE START",false});
            var after=garage.Snapshot;
            Assert.That(after.Credits,Is.EqualTo(before.Credits));
            Assert.That(after.Races,Is.EqualTo(before.Races));
            Assert.That(after.Wins,Is.EqualTo(before.Wins));
            Assert.That(after.BestSeconds,Is.EqualTo(before.BestSeconds));
            director.NextRace();director.ToggleEvent();
            Assert.That(director.IsPractice,Is.False);
            Assert.That(director.InTournament,Is.False);
            LogAssert.NoUnexpectedReceived();
        }
        private static void AssertRendered(Graphic graphic)
        {
            var renderer=graphic.GetComponent<CanvasRenderer>();
            Assert.That(renderer,Is.Not.Null,graphic.name+" requires a CanvasRenderer");
            // Inspect the renderer-owned mesh; do not allocate or destroy it.
            var mesh=renderer.GetMesh();
            Assert.That(mesh,Is.Not.Null,graphic.name+" has no submitted UI mesh");
            Assert.That(mesh.vertexCount,Is.GreaterThan(0),graphic.name+" did not submit a UI mesh");
            Assert.That(graphic.rectTransform.rect.width,Is.GreaterThan(0));
            Assert.That(graphic.rectTransform.rect.height,Is.GreaterThan(0));
        }
    }
}

