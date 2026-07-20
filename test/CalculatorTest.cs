using ConsoleApp2;
using System;
using Xunit;
using ConsoleApp2;

namespace test
{
    public class CalculatorTest
    {
        [Fact]
        public void Sum()
        {
            var calculator = new Calculator();
            int result = calculator.sum(2, 3);
            Assert.Equal(5, result);
        }

        [Theory]
        [InlineData(5, 3, 2)]
        [InlineData(-1, -2, 1)]
        [InlineData(0, 0, 0)]
        public void Subtract_Works(int a, int b, int expected)
        {
            var calculator = new Calculator();
            int result = calculator.subtract(a, b);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(2, 3, 6.0)]
        [InlineData(-2, 3, -6.0)]
        [InlineData(0, 5, 0.0)]
        public void Multiply_Works(int a, int b, double expected)
        {
            var calculator = new Calculator();
            double result = calculator.multiply(a, b);
            Assert.Equal(expected, result, 5);
        }

        [Theory]
        [InlineData(6, 3, 2.0)]
        [InlineData(7, 2, 3.5)]
        [InlineData(-6, 3, -2.0)]
        public void Divide_Works(int a, int b, double expected)
        {
            var calculator = new Calculator();
            double result = calculator.divide(a, b);
            Assert.Equal(expected, result, 5);
        }

        [Fact]
        public void Divide_ByZero_Throws()
        {
            var calculator = new Calculator();
            Assert.Throws<DivideByZeroException>(() => calculator.divide(5, 0));
        }
    }
}
