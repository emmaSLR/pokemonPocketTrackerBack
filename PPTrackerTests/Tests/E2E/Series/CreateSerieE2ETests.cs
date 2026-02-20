using pokemonPocketTrackerBank.DTOs;
using PPTrackerTests.Helpers;
using System.Net;
using System.Net.Http.Json;

namespace PPTrackerTests.Tests.E2E.Series
{

    public class CreateSeriesE2ETests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public CreateSeriesE2ETests(CustomWebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task CreateSerie()
        {
            var response=await _client.PostAsJsonAsync("/api/series", new { Name = "Test Name" });

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            
            var content = await response.Content.ReadFromJsonAsync<SerieShortDto>();
            Assert.Equal("Test Name", content?.Name);


        }

        [Theory]
        [InlineData("Doublon", "Doublon", HttpStatusCode.BadRequest)]
        [InlineData("First", "Second", HttpStatusCode.Created)]
        public async Task CreateSerie_WhenNameExists(string firstEntry, string secondEntry, HttpStatusCode responseWaited)
        {
            await _client.PostAsJsonAsync("/api/series", new { Name = firstEntry });

            var response = await _client.PostAsJsonAsync("/api/series", new { Name = secondEntry });

            Assert.Equal(responseWaited, response.StatusCode);
        }

        [Theory]
        [InlineData("", HttpStatusCode.BadRequest)]
        [InlineData("   ", HttpStatusCode.BadRequest)]
        public async Task CreateSerie_WhenNameEmpty(string serieName, HttpStatusCode responseWaited)
        {
            var response = await _client.PostAsJsonAsync("/api/series", new { Name = serieName });

            Assert.Equal(responseWaited, response.StatusCode);

            var getResponse = await _client.GetAsync($"/api/series");
            var list = await getResponse.Content.ReadFromJsonAsync<List<SerieReadDto>>();
            Assert.Empty(list!);
        }
     
    }
}
