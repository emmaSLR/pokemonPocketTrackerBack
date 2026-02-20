using pokemonPocketTrackerBank.DTOs;
using PPTrackerTests.Helpers;
using System.Net;
using System.Net.Http.Json;
using static pokemonPocketTrackerBank.DTOs.ExtensionDTOs;

namespace PPTrackerTests.Tests.E2E.Series
{
    public class GetSeriesE2ETests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public GetSeriesE2ETests(CustomWebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Theory]
        [InlineData("?name=Pokemon", 1)]
        [InlineData("?id=1", 1)]             
        [InlineData("?id=1&name=Pokemon", 1)]
        [InlineData("", 2)]     
        [InlineData("?name=Inexistant", 0)]
        public async Task GetAllSeries_ShouldFilterCorrectly(string queryString, int expectedCount)
        {
            await _client.PostAsJsonAsync("/api/series", new { Name = "Pokemon" });
            await _client.PostAsJsonAsync("/api/series", new { Name = "Magic" });

            var response = await _client.GetAsync($"/api/series{queryString}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var results = await response.Content.ReadFromJsonAsync<List<SerieReadDto>>();

            Assert.NotNull(results);
            Assert.Equal(expectedCount, results.Count);
        }

        [Fact]
        public async Task GetExtensionsBySerie_ReturnsOnlyRelatedExtensions()
        {
            var s1 = await _client.PostAsJsonAsync("/api/series", new { Name = "Série A" });
            var serieA = await s1.Content.ReadFromJsonAsync<SerieReadDto>();

            var s2 = await _client.PostAsJsonAsync("/api/series", new { Name = "Série B" });
            var serieB = await s2.Content.ReadFromJsonAsync<SerieReadDto>();

            await _client.PostAsJsonAsync("/api/extensions", new { Name = "Ext A", SerieId = serieA!.Id });
            await _client.PostAsJsonAsync("/api/extensions", new { Name = "Ext B", SerieId = serieB!.Id });

            var response = await _client.GetAsync($"/api/series/{serieA.Id}/extensions");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var results = await response.Content.ReadFromJsonAsync<List<ExtensionReadDto>>();

            Assert.Single(results!);
            Assert.All(results!, e => Assert.Equal(serieA.Id, e.Serie!.Id));
            Assert.Contains(results!, e => e.Name == "Ext A");
        }
    }
}

