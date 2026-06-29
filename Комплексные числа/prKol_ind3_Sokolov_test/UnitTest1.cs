using Microsoft.VisualStudio.TestTools.UnitTesting;
using prKol_ind3_Sokolov;

namespace prKol_ind3_Sokolov_test
{
    [TestClass]
    public class UnitTest1
    {
        //ТЕСТЫ СЛОЖЕНИЯ

        [TestMethod]
        public void Add_TwoPositiveNumbers_ReturnsCorrectResult()
        {
            ComplexNumber z1 = new ComplexNumber(3, 4);
            ComplexNumber z2 = new ComplexNumber(1, 2);

            ComplexNumber result = z1.Add(z2);

            Assert.AreEqual(4, result.Real);
            Assert.AreEqual(6, result.Imaginary);
        }

        [TestMethod]
        public void Add_TwoNegativeNumbers_ReturnsCorrectResult()
        {
            ComplexNumber z1 = new ComplexNumber(-3, -4);
            ComplexNumber z2 = new ComplexNumber(-1, -2);

            ComplexNumber result = z1.Add(z2);

            Assert.AreEqual(-4, result.Real);
            Assert.AreEqual(-6, result.Imaginary);
        }

        [TestMethod]
        public void Add_WithZero_ReturnsSameNumber()
        {
            ComplexNumber z1 = new ComplexNumber(3, 4);
            ComplexNumber zero = new ComplexNumber(0, 0);

            ComplexNumber result = z1.Add(zero);

            Assert.AreEqual(3, result.Real);
            Assert.AreEqual(4, result.Imaginary);
        }

        //ТЕСТЫ ВЫЧИТАНИЯ

        [TestMethod]
        public void Subtract_TwoPositiveNumbers_ReturnsCorrectResult()
        {
            ComplexNumber z1 = new ComplexNumber(5, 7);
            ComplexNumber z2 = new ComplexNumber(2, 3);

            ComplexNumber result = z1.Subtract(z2);

            Assert.AreEqual(3, result.Real);
            Assert.AreEqual(4, result.Imaginary);
        }

        [TestMethod]
        public void Subtract_EqualNumbers_ReturnsZero()
        {
            ComplexNumber z1 = new ComplexNumber(3, 4);
            ComplexNumber z2 = new ComplexNumber(3, 4);

            ComplexNumber result = z1.Subtract(z2);

            Assert.AreEqual(0, result.Real);
            Assert.AreEqual(0, result.Imaginary);
        }

        //ТЕСТЫ УМНОЖЕНИЯ

        [TestMethod]
        public void Multiply_TwoPositiveNumbers_ReturnsCorrectResult()
        {
            // (3 + 4i) * (1 + 2i) = -5 + 10i
            ComplexNumber z1 = new ComplexNumber(3, 4);
            ComplexNumber z2 = new ComplexNumber(1, 2);

            ComplexNumber result = z1.Multiply(z2);

            Assert.AreEqual(-5, result.Real);
            Assert.AreEqual(10, result.Imaginary);
        }

        [TestMethod]
        public void Multiply_WithZero_ReturnsZero()
        {
            ComplexNumber z1 = new ComplexNumber(3, 4);
            ComplexNumber zero = new ComplexNumber(0, 0);

            ComplexNumber result = z1.Multiply(zero);

            Assert.AreEqual(0, result.Real);
            Assert.AreEqual(0, result.Imaginary);
        }

        [TestMethod]
        public void Multiply_WithOne_ReturnsSameNumber()
        {
            ComplexNumber z1 = new ComplexNumber(3, 4);
            ComplexNumber one = new ComplexNumber(1, 0);

            ComplexNumber result = z1.Multiply(one);

            Assert.AreEqual(3, result.Real);
            Assert.AreEqual(4, result.Imaginary);
        }

        //ТЕСТЫ ToString

        [TestMethod]
        public void ToString_PositiveImaginary_ReturnsCorrectFormat()
        {
            ComplexNumber z = new ComplexNumber(3, 4);
            string result = z.ToString();
            Assert.AreEqual("3 + 4i", result);
        }

        [TestMethod]
        public void ToString_NegativeImaginary_ReturnsCorrectFormat()
        {
            ComplexNumber z = new ComplexNumber(3, -4);
            string result = z.ToString();
            Assert.AreEqual("3 - 4i", result);
        }
    }
}