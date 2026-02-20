using pokemonPocketTrackerBank.DTOs;
using PPTrackerTests.Helpers;
using System.Net;
using System.Net.Http.Json;

namespace PPTrackerTests.Tests.E2E.Series
{
    public class UpdateSeriesE2ETests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public UpdateSeriesE2ETests(CustomWebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task UpdateSerie()
        {
            await _client.PostAsJsonAsync("/api/series", new { Name = "Old Name" });

            var response = await _client.PutAsJsonAsync("/api/series/"+1, new { Name = "Test Name" });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var content = await response.Content.ReadFromJsonAsync<SerieShortDto>();
            Assert.Equal("Test Name", content?.Name);
        }

        [Theory]
        [InlineData("Doublon", "Doublon", HttpStatusCode.BadRequest)]
        [InlineData("First", "Second", HttpStatusCode.OK)]
        public async Task UpdateSerie_WhenNameAlreadyExists(string firstEntry, string secondEntry, HttpStatusCode responseWaited)
        {
            await _client.PostAsJsonAsync("/api/series", new { Name = firstEntry });
            var item = await _client.PostAsJsonAsync("/api/series", new { Name = firstEntry + 'A' });

            var response = await _client.PutAsJsonAsync("/api/series/2", new { Name = secondEntry });

            Assert.Equal(responseWaited, response.StatusCode);
        }

        [Theory]
        [InlineData("", HttpStatusCode.MethodNotAllowed)]
        [InlineData("   ", HttpStatusCode.MethodNotAllowed)]
        public async Task UpdateSerie_WhenNameEmpty(string serieName, HttpStatusCode responseWaited)
        {
            await _client.PostAsJsonAsync("/api/series", new { Name = "Hello" });

            var response = await _client.PostAsJsonAsync("/api/series/1", new { Name = serieName });

            Assert.Equal(responseWaited, response.StatusCode);
        }

        [Fact]
        public async Task UpdateSerie_WhenIdDoesNotExist()
        {
            int idNotExisting = 5;
            await _client.PostAsJsonAsync("/api/series", new { Name = "Hello" });

            var response = await _client.PostAsJsonAsync("/api/series/" + idNotExisting, new { Name = "Hi" });

            Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
        }
    }
}


