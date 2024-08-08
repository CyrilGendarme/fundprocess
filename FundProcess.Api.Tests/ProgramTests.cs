using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace FundProcess.Api.Tests
{
    /// <summary>
    /// Contains tests for the <see cref="Program"/> class.
    /// </summary>
    public class ProgramTests
    {
        [Fact]
        public void CreateHostBuilder_InitializesHostWithDefaults()
        {
            var args = new string[] { };
            var hostBuilder = Program.CreateHostBuilder(args);

            Assert.NotNull(hostBuilder);

            var host = hostBuilder.Build();
            Assert.NotNull(host);
        }
    }
}