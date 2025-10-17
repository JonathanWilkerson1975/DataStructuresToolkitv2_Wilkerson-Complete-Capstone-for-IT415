using NUnit.Framework;
using System.Diagnostics;
using DataStructuresToolkitv2_Wilkerson;  // Updated namespace

namespace DataStructuresToolkitv2.Tests
{
    [TestFixture]
    public class ComplexityTester_Testsv2
    {
        private ComplexityTesterv2 _tester;

        [SetUp]
        public void Setup()
        {
            _tester = new ComplexityTesterv2();
        }

        [Test]
        public void TestConstantScenario()
        {
            // Arrange
            Stopwatch sw = new Stopwatch();

            // Act & Assert for multiple sizes
            for (int n = 10; n <= 1000; n *= 10)
            {
                sw.Restart();
                string result = _tester.RunConstantScenario(n);
                sw.Stop();

                // Output timing results
                TestContext.WriteLine($"O(1) - n={n}: {sw.ElapsedTicks} ticks");

                // Verify correctness
                Assert.IsNotNull(result);
                Assert.IsTrue(result.Contains("Constant"));
            }
        }

        [Test]
        public void TestLinearScenario()
        {
            // Arrange
            Stopwatch sw = new Stopwatch();

            // Act & Assert for multiple sizes
            for (int n = 10; n <= 1000; n *= 10)
            {
                sw.Restart();
                string result = _tester.RunLinearScenario(n);
                sw.Stop();

                // Output timing results
                TestContext.WriteLine($"O(n) - n={n}: {sw.ElapsedTicks} ticks");

                // Verify correctness
                Assert.IsNotNull(result);
                Assert.IsTrue(result.Length > 0);
                StringAssert.Contains("0", result);
            }
        }

        [Test]
        public void TestQuadraticScenario()
        {
            // Arrange
            Stopwatch sw = new Stopwatch();

            // Act & Assert for multiple sizes (smaller due to O(n²))
            for (int n = 10; n <= 100; n *= 10)
            {
                sw.Restart();
                string result = _tester.RunQuadraticScenario(n);
                sw.Stop();

                // Output timing results
                TestContext.WriteLine($"O(n²) - n={n}: {sw.ElapsedTicks} ticks");

                // Verify correctness
                Assert.IsNotNull(result);
                Assert.IsTrue(result.Length > 0);
                StringAssert.Contains("[0,0]", result);
            }
        }
    }
}