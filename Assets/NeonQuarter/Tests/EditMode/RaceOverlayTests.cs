using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.TestTools;
namespace NeonQuarter.Tests
{
    public sealed class RaceOverlayTests
    {
        [Test]public void OverlayLabelsDoNotShareObjectsWithImages()
        {
            var root=new GameObject("Overlay regression",typeof(RectTransform));
            GarageArtwork artwork=null;
            try
            {
                artwork=new GarageArtwork();
                var overlay=root.AddComponent<RaceOverlay>();
                Assert.DoesNotThrow(()=>overlay.Configure(root.transform,null,()=>false,()=>{},()=>{},artwork));
                var labels=root.GetComponentsInChildren<Text>(true);
                Assert.That(System.Array.Exists(labels,label=>label.text=="YOUR TIME"),Is.True);
                Assert.That(System.Array.Exists(labels,label=>label.text=="RIVAL TIME"),Is.True);
                foreach(var label in labels)
                {
                    Assert.That(label.GetComponent<Image>(),Is.Null);
                    Assert.That(label.GetComponents<Graphic>().Length,Is.EqualTo(1));
                }
                Assert.That(root.GetComponentsInChildren<Button>(true).Length,Is.EqualTo(2));
                LogAssert.NoUnexpectedReceived();
            }
            finally{Object.DestroyImmediate(root);artwork?.Dispose();}
        }
    }
}
