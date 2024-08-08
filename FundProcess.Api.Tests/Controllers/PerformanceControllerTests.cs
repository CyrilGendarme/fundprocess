using Microsoft.AspNetCore.Mvc;
using FundProcess.Api.Models;
using FundProcess.Api.Controllers;
using FundProcess.Performance;
using Moq;
using System;
using Xunit;

namespace FundProcess.Api.Tests.Controllers
{
    /// <summary>
    /// Contains tests for the <see cref="PerformanceController"/> class.
    /// </summary>
    public class PerformanceControllerTests
    {
        private readonly PerformanceController _controller;
        private readonly Mock<IPerformanceCalculator> _mockPerformanceCalculator;

        public PerformanceControllerTests()
        {
            _mockPerformanceCalculator = new Mock<IPerformanceCalculator>();
            _controller = new PerformanceController(_mockPerformanceCalculator.Object);
        }

        [Fact]
        public void CalculatePerformance_EmptyDataset_ReturnsBadRequest()
        {
            // Arrange
            var request = new PerformanceRequest
            {
                Dataset = Array.Empty<Tuple<DateTime, double>>(),
                FromDate = DateTime.UtcNow.AddDays(-1),
                ToDate = DateTime.UtcNow
            };

            _mockPerformanceCalculator.Setup(c => c.GetPerformance(request.Dataset, request.FromDate, request.ToDate))
                                      .Throws(new ArgumentException("Dataset is required and cannot be empty."));

            // Act
            var result = _controller.CalculatePerformance(request);

            // Assert
            var actionResult = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal("Dataset is required and cannot be empty.", actionResult.Value);
        }

        [Fact]
        public void CalculatePerformance_NullDataset_ReturnsBadRequest()
        {
            // Arrange
            var request = new PerformanceRequest
            {
                Dataset = null,
                FromDate = DateTime.UtcNow.AddDays(-1),
                ToDate = DateTime.UtcNow
            };

            _mockPerformanceCalculator.Setup(c => c.GetPerformance(request.Dataset, request.FromDate, request.ToDate))
                                      .Throws(new ArgumentException("Dataset is required and cannot be empty."));

            // Act
            var result = _controller.CalculatePerformance(request);

            // Assert
            var actionResult = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal("Dataset is required and cannot be empty.", actionResult.Value);
        }

        [Fact]
        public void CalculatePerformance_ValidData_ReturnsExpectedPerformance()
        {
            // Arrange
            var request = new PerformanceRequest
            {
                Dataset = new Tuple<DateTime, double>[]
                {
                    Tuple.Create(DateTime.UtcNow, 100.0)
                },
                FromDate = DateTime.UtcNow.AddDays(-1),
                ToDate = DateTime.UtcNow
            };
            var expectedPerformance = 0.2;
            _mockPerformanceCalculator.Setup(c => c.GetPerformance(request.Dataset, request.FromDate, request.ToDate))
                                      .Returns(expectedPerformance);

            // Act
            var result = _controller.CalculatePerformance(request);

            // Assert
            var actionResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(expectedPerformance, actionResult.Value);
        }
    }
}
