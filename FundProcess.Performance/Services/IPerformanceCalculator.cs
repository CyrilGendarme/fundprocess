using System;

/// <summary>
/// Defines a contract for calculating performance based on a dataset and date range.
/// </summary>
public interface IPerformanceCalculator
{
    /// <summary>
    /// Calculates the performance of a dataset over a specified date range.
    /// </summary>
    /// <param name="dataset">An array of tuples containing dates and corresponding values.</param>
    /// <param name="fromDate">The start date of the range to calculate performance.</param>
    /// <param name="toDate">The end date of the range to calculate performance.</param>
    /// <returns>A double representing the performance.</returns>
    double GetPerformance(Tuple<DateTime, double>[]? dataset, DateTime fromDate, DateTime toDate);
}
