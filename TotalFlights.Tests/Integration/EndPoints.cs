using System.Net;
using System.Text;

namespace TotalFlights.Tests.Integration
{
    public class CalculateEndPoints : IClassFixture<TotalFlightsWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public CalculateEndPoints(TotalFlightsWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task CalculatePath_ReturnsExpectedResult()
        {
            // Act
            var response = await _client.PostAsync(
                "/calculate", 
                new StringContent("[\r\n  {\r\n    \"SourceCode\": \"SFO\",\r\n    \"DestinationCode\": \"EWR\"\r\n  }\r\n]", Encoding.UTF8, "application/json")
            );

            // Assert
            response.EnsureSuccessStatusCode();
            Assert.Equal("application/json; charset=utf-8",
                         response.Content.Headers.ContentType?.ToString());
        }

        [Fact]
        public async Task CalculatePath_Returns422()
        {
            // Act
            var response = await _client.PostAsync(
                "/calculate",
                new StringContent("[\r\n  {\r\n    \"SourceCode\": \"\",\r\n    \"DestinationCode\": \"EWR\"\r\n  }\r\n]", Encoding.UTF8, "application/json")
            );

            // Assert
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }
    }
}
