using System;
using Xunit;

namespace FundProcess.Performance.Tests
{
    /// <summary>
    /// Contains unit tests for the <see cref="PerformanceCalculator"/> class.
    /// </summary>
    public class PerformanceCalculatorTests
    {
        private readonly IPerformanceCalculator _performanceCalculator;

        public PerformanceCalculatorTests()
        {
            _performanceCalculator = new PerformanceCalculator();
        }

        [Fact]
        public void GetPerformance_ValidData_ReturnsExpectedPerformance()
        {
            var dataset = new[]
            {
                Tuple.Create(new DateTime(2023, 1, 1), 100.0),
                Tuple.Create(new DateTime(2023, 2, 1), 110.0),
                Tuple.Create(new DateTime(2023, 3, 1), 120.0)
            };
            var fromDate = new DateTime(2023, 1, 1);
            var toDate = new DateTime(2023, 3, 1);
            var expectedPerformance = 0.20; // This may need adjustment based on your logic

            var actualPerformance = _performanceCalculator.GetPerformance(dataset, fromDate, toDate);

            // 1e-10 values sued to hanle floating point numbers precision loss
            Assert.InRange(actualPerformance, expectedPerformance - 1e-10, expectedPerformance + 1e-10);
        }

        [Fact]
        public void GetPerformance_NotEnoughData_ThrowsInvalidOperationException()
        {
            var dataset = new[]
            {
                Tuple.Create(new DateTime(2023, 1, 1), 100.0)
            };
            var fromDate = new DateTime(2023, 1, 1);
            var toDate = new DateTime(2023, 3, 1);

            Assert.Throws<InvalidOperationException>(() => _performanceCalculator.GetPerformance(dataset, fromDate, toDate));
        }

        [Fact]
        public void GetPerformance_EmptyDataset_ThrowsArgumentException()
        {
            var dataset = new Tuple<DateTime, double>[0];
            var fromDate = new DateTime(2023, 1, 1);
            var toDate = new DateTime(2023, 3, 1);

            Assert.Throws<ArgumentException>(() => _performanceCalculator.GetPerformance(dataset, fromDate, toDate));
        }
    }
}
