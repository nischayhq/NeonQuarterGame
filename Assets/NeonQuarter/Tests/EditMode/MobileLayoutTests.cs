using NUnit.Framework;
using UnityEngine;
namespace NeonQuarter.Tests
{
    public sealed class MobileLayoutTests
    {
        [Test]public void SafeAreaHandlesZeroScreenWithoutDivision()
        {Assert.That(SafeArea.Normalized(new Rect(0,0,100,100),Vector2.zero),Is.EqualTo(new Rect(0,0,1,1)));}
        [Test]public void NotchInsetsProduceExpectedAnchors()
        {
            var rect=SafeArea.Normalized(new Rect(100,0,1800,1000),new Vector2(2000,1000));
            Assert.That(rect.xMin,Is.EqualTo(.05f).Within(.0001));Assert.That(rect.xMax,Is.EqualTo(.95f).Within(.0001));
        }
        [Test]public void OutOfRangeAreaIsClamped()
        {Assert.That(SafeArea.Normalized(new Rect(-10,-10,2020,1020),new Vector2(2000,1000)),Is.EqualTo(new Rect(0,0,1,1)));}
        [Test]public void EmptyAreaFallsBackToFullScreen()
        {Assert.That(SafeArea.Normalized(new Rect(10,10,0,0),new Vector2(2000,1000)),Is.EqualTo(new Rect(0,0,1,1)));}
    }
}
