using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace TotalFlights.Tests.Integration
{
    public class TotalFlightsWebApplicationFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Replace DbContext, auth, external clients, etc.
            });

            builder.UseEnvironment("Testing");
        }
    }
}
