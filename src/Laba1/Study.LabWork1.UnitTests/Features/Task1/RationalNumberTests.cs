using System;
using System.Collections.Generic;
using System.Text;
using Study.LabWork1.Features.Task1;

namespace Study.LabWork1.UnitTests.Features.Task1
{
    [TestFixture]
    internal class RationalNumberTests
    {
        [Test]
        [TestCase(7,2,"7/2")]
        [TestCase(7, 14, "1/2")]
        [TestCase(-7, 2, "-7/2")]
        [TestCase(7, 7, "1")]
        public void ToString_NormalFormat(int numerator, int denomenator, string format)
        {
            var r = new RationalNumber(numerator, denomenator);

            Assert.That(r.ToString(), Is.EqualTo(format), $"Проверка формата вывода");
        }

        [Test]
        public void Constructor_WithValidParameters()
        {
            var rational = new RationalNumber(3, 4);

            Assert.Multiple(() =>
            {
                Assert.That(rational.Numerator, Is.EqualTo(3));
                Assert.That(rational.Denоminator, Is.EqualTo(4));
            });
        }

        [Test]
        public void Constructor_DenomeratorZero()
        {
            Assert.Throws<DivideByZeroException>(() => new RationalNumber(1, 0));
        }

        [Test]
        [TestCase(1, 2, 1, 3, 5, 6)]
        [TestCase(1, 2, 1, 2, 1, 1)]
        [TestCase(1, 2, -1, 4, 1, 4)]
        public void OperatorPlus(int n1, int d1, int n2, int d2, int expectedNum, int expectedDen)
        {
            var r1 = new RationalNumber(n1, d1);
            var r2 = new RationalNumber(n2, d2);
            var result = r1 + r2;

            Assert.Multiple(() =>
            {
                Assert.That(result.Numerator, Is.EqualTo(expectedNum));
                Assert.That(result.Denоminator, Is.EqualTo(expectedDen));
            });
        }

        [Test]
        [TestCase(3, 4, 1, 4, 1, 2)]
        [TestCase(1, 2, 1, 2, 0, 1)]
        [TestCase(-1, 2, 1, 4, -3, 4)]
        public void OperatorMinus(int n1, int d1, int n2, int d2, int expectedNum, int expectedDen)
        {
            var r1 = new RationalNumber(n1, d1);
            var r2 = new RationalNumber(n2, d2);
            var result = r1 - r2;

            Assert.Multiple(() =>
            {
                Assert.That(result.Numerator, Is.EqualTo(expectedNum));
                Assert.That(result.Denоminator, Is.EqualTo(expectedDen));
            });
        }

        [Test]
        [TestCase(2, 3, 3, 5, 2, 5)]
        [TestCase(-2, 3, 3, 5, -2, 5)]
        [TestCase(0, 1, 5, 7, 0, 1)]
        public void OperatorMultiply(int n1, int d1, int n2, int d2, int expectedNum, int expectedDen)
        {
            var r1 = new RationalNumber(n1, d1);
            var r2 = new RationalNumber(n2, d2);
            var result = r1 * r2;

            Assert.Multiple(() =>
            {
                Assert.That(result.Numerator, Is.EqualTo(expectedNum));
                Assert.That(result.Denоminator, Is.EqualTo(expectedDen));
            });
        }

        [Test]
        [TestCase(2, 3, 4, 5, 5, 6)]
        [TestCase(1, 2, 2, 3, 3, 4)]
        public void OperatorDivide(int n1, int d1, int n2, int d2, int expectedNum, int expectedDen)
        {
            var r1 = new RationalNumber(n1, d1);
            var r2 = new RationalNumber(n2, d2);
            var result = r1 / r2;

            Assert.Multiple(() =>
            {
                Assert.That(result.Numerator, Is.EqualTo(expectedNum));
                Assert.That(result.Denоminator, Is.EqualTo(expectedDen));
            });
        }

        [Test]
        public void OperatorDivide_ByZero()
        {
            var r1 = new RationalNumber(1, 2);
            var r2 = new RationalNumber(0, 5);
            Assert.Throws<DivideByZeroException>(() => { var result = r1 / r2; });
        }

        [Test]
        [TestCase(3, 4, -3, 4)]
        [TestCase(-3, 4, 3, 4)]
        public void OperatorUnaryMinus(int n, int d, int expectedNum, int expectedDen)
        {
            var r = new RationalNumber(n, d);
            var result = -r;

            Assert.Multiple(() =>
            {
                Assert.That(result.Numerator, Is.EqualTo(expectedNum));
                Assert.That(result.Denоminator, Is.EqualTo(expectedDen));
            });
        }

        [Test]
        [TestCase(1, 2, 2, 4, true)]
        [TestCase(1, 2, 2, 3, false)]
        public void OperatorEquals(int n1, int d1, int n2, int d2, bool expected)
        {
            var r1 = new RationalNumber(n1, d1);
            var r2 = new RationalNumber(n2, d2);
            Assert.That(r1 == r2, Is.EqualTo(expected));
        }

        [Test]
        [TestCase(1, 3, 1, 2, true)]
        [TestCase(1, 2, 1, 3, false)]
        public void OperatorLessThan(int n1, int d1, int n2, int d2, bool expected)
        {
            var r1 = new RationalNumber(n1, d1);
            var r2 = new RationalNumber(n2, d2);
            Assert.That(r1 < r2, Is.EqualTo(expected));
        }

        [Test]
        [TestCase(1, 3, 1, 2, true)]
        [TestCase(1, 2, 1, 2, true)]
        public void OperatorLessOrEqualsThan(int n1, int d1, int n2, int d2, bool expected)
        {
            var r1 = new RationalNumber(n1, d1);
            var r2 = new RationalNumber(n2, d2);
            Assert.That(r1 <= r2, Is.EqualTo(expected));
        }
    }
}
