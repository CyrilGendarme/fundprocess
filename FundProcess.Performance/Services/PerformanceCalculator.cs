// PerformanceCalculator.cs
using System;
using System.Linq;

namespace FundProcess.Performance
{
    /// <summary>
    /// Provides functionality to calculate performance based on a dataset and date range.
    /// </summary>
    public class PerformanceCalculator : IPerformanceCalculator
    {
        /// <inheritdoc/>
        public double GetPerformance(Tuple<DateTime, double>[]? dataset, DateTime fromDate, DateTime toDate)
        {
            if (dataset == null || !dataset.Any())
            {
                throw new ArgumentException("Dataset cannot be null or empty.");
            }

            var filteredData = dataset
                .Where(d => d.Item1 >= fromDate && d.Item1 <= toDate)
                .OrderBy(d => d.Item1)
                .ToArray();

            if (filteredData.Length < 2)
            {
                throw new InvalidOperationException("Not enough data points between the specified dates.");
            }

            double firstValue = filteredData.First().Item2;
            double lastValue = filteredData.Last().Item2;

            return (lastValue / firstValue) - 1;
        }
    }
}