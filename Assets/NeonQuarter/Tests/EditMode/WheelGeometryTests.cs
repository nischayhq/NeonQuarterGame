using NUnit.Framework;
using UnityEngine;

namespace NeonQuarter.Tests
{
    public sealed class WheelGeometryTests
    {
        [TestCase(0,43)] [TestCase(1,44)] [TestCase(2,41)]
        public void BodyMaskContainsBothAxlesButPreservesRoofAndDoor(int car,int height)
        {
            for(int axle=0;axle<2;axle++)
            {
                Vector2 center=WheelArtwork.Center(car,axle,height);
                Assert.That(WheelArtwork.Contains(car,(int)center.x,(int)center.y,height),Is.True);
                Assert.That(WheelArtwork.Contains(car,(int)center.x,height-2,height),Is.False);
                Assert.That(WheelArtwork.Contains(car,(int)center.x+13,(int)center.y,height),Is.False);
            }
            Assert.That(WheelArtwork.Contains(car,96,12,height),Is.False);
        }
    }
}
