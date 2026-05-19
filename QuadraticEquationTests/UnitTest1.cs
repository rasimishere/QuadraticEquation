using Xunit;
using QuadraticEquationApp;

namespace QuadraticEquationTests
{
    public class UnitTest1
    {
        [Fact]
        public void NoRealRoots_ReturnsEmptyArray()
        {
            var result = QuadraticSolver.Solve(1, 0, 1);

            Assert.Empty(result);
        }

        [Fact]
        public void OneRealRoot_ReturnsSingleValue()
        {
            var result = QuadraticSolver.Solve(1, 2, 1);

            Assert.Single(result);
            Assert.Equal(-1, result[0], 5);
        }

        [Fact]
        public void TwoRealRoots_ReturnsTwoValues()
        {
            var result = QuadraticSolver.Solve(1, -3, 2);

            Assert.Equal(2, result.Length);
            Assert.Contains(1, result);
            Assert.Contains(2, result);
        }

        [Theory]
        [InlineData(1, -5, 6, 2)]
        [InlineData(1, -3, 2, 2)]
        [InlineData(1, 2, 1, 1)]
        [InlineData(1, 0, 1, 0)]
        public void CheckNumberOfRoots(
            double a,
            double b,
            double c,
            int expectedCount)
        {
            var result = QuadraticSolver.Solve(a, b, c);

            Assert.Equal(expectedCount, result.Length);
        }
    }
}