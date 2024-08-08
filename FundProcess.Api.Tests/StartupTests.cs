using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace FundProcess.Api.Tests
{
    /// <summary>
    /// Contains tests for the <see cref="Startup"/> class.
    /// </summary>
    public class StartupTests : IClassFixture<WebApplicationFactory<Startup>>
    {
        private readonly WebApplicationFactory<Startup> _factory;

        public StartupTests(WebApplicationFactory<Startup> factory)
        {
            _factory = factory;
        }

        [Fact]
        public void ConfigureServices_RegistersExpectedServices()
        {
            // Arrange
            var serviceProvider = _factory.Services;

            // Act
            var controllerActivator = serviceProvider.GetService(typeof(IControllerActivator));

            // Assert
            Assert.NotNull(controllerActivator);
        }

        [Fact]
        public async Task Configure_SetsUpMiddlewareAndRouting()
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act
            var response = await client.GetAsync("/");

            // Assert
            Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}