using Microsoft.AspNetCore.Mvc;
using FundProcess.Performance;
using FundProcess.Api.Models;
using System;

namespace FundProcess.Api.Controllers
{
    /// <summary>
    /// Provides endpoints for calculating performance based on a dataset and date range.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class PerformanceController : ControllerBase
    {
        private readonly IPerformanceCalculator _performanceCalculator;

        public PerformanceController(IPerformanceCalculator performanceCalculator)
        {
            _performanceCalculator = performanceCalculator;
        }

        /// <summary>
        /// Calculates performance based on the provided dataset and date range.
        /// </summary>
        /// <param name="request">The request object containing the dataset and date range for the performance calculation.</param>
        /// <returns>An <see cref="ActionResult{T}"/> containing the performance value if successful; otherwise, a <see cref="BadRequestResult"/> with an error message.</returns>
        [HttpPost]
        public ActionResult<double> CalculatePerformance([FromBody] PerformanceRequest request)
        {
            try
            {
                var performance = _performanceCalculator.GetPerformance(
                    request.Dataset, request.FromDate, request.ToDate);
                return Ok(performance);
            }
            // Possible exception type throw by PerformanceCalculator
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An unexpected error occurred.");
            }
        }
    }
}
