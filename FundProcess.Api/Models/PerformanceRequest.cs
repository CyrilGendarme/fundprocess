using System;

namespace FundProcess.Api.Models
{
    public class PerformanceRequest
    {
        // Nullable because the client may not provide a dataset.
        // (case tested in FundProcess.Api.Tests)
        public Tuple<DateTime, double>[]? Dataset { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
}
