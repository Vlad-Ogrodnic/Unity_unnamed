using Game.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public class ProjectileRingTests
    {
        [Test]
        public void ShiftedRing_FiresThroughTheMiddleOfTheOtherRingsGaps()
        {
            const int count = 10;
            for (int i = 0; i < count; i++)
            {
                float nearest = float.MaxValue;
                for (int j = 0; j < count; j++)
                    nearest = Mathf.Min(nearest, Vector3.Angle(ProjectileRing.Direction(i, count, true), ProjectileRing.Direction(j, count, false)));
                Assert.That(nearest, Is.EqualTo(18f).Within(0.1f));
            }
        }
    }
}
