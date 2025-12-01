using System.Threading.Tasks;
using Xunit;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Api.Tests
{
    public class ParceirosControllerTests : IClassFixture<WebApplicationFactory<Api.Program>>
    {
        private readonly HttpClient _client;

        public ParceirosControllerTests(WebApplicationFactory<Api.Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetParceiros_ReturnsStatusCode200()
        {
            // Arrange
            var request = "/api/parceiros";  // o endpoint que você criou

            // Act
            var response = await _client.GetAsync(request);

            // Assert
            response.EnsureSuccessStatusCode();
        }
    }
}