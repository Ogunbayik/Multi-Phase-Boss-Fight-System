using CharacterKit.Boss;
using NUnit.Framework;

namespace CharacterKit.Tests
{
    public class UtilityCurvesTests
    {
        // min 2, idealMin 4, idealMax 8, max 10
        [TestCase(1f, 0f)]
        [TestCase(2f, 0f)]
        [TestCase(3f, 0.5f)]
        [TestCase(4f, 1f)]
        [TestCase(6f, 1f)]
        [TestCase(8f, 1f)]
        [TestCase(9f, 0.5f)]
        [TestCase(10f, 0f)]
        [TestCase(11f, 0f)]
        public void Trapezoid_ReturnsExpectedValue(float value, float expected)
        {
            float result = UtilityCurves.Trapezoid(value, 2f, 4f, 8f, 10f);

            Assert.AreEqual(expected, result, 0.0001f);
        }

        [Test]
        public void Trapezoid_WithoutRampUp_IsFullAtTheMinimum()
        {
            // Swing eğrisi: min ile idealMin aynı, 0 mesafede tam puan.
            Assert.AreEqual(1f, UtilityCurves.Trapezoid(0f, 0f, 0f, 2.5f, 4f), 0.0001f);
            Assert.AreEqual(0.5f, UtilityCurves.Trapezoid(3.25f, 0f, 0f, 2.5f, 4f), 0.0001f);
        }
    }
}