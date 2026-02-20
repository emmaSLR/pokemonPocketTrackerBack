using Microsoft.AspNetCore.Http.HttpResults;
using pokemonPocketTrackerBank.DTOs;
using PPTrackerTests.Helpers;
using System.Net;
using System.Net.Http.Json;
using static pokemonPocketTrackerBank.DTOs.ExtensionDTOs;

namespace PPTrackerTests.Tests.E2E.Extension
{
    public class ExtensionE2ETests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public ExtensionE2ETests(CustomWebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }


        [Fact]
        public async Task CreateExtension_ReturnsOk_WhenDataIsValid()
        {
            var sRes = await _client.PostAsJsonAsync("/api/series", new { Name = "Série Test" });
            var serie = await sRes.Content.ReadFromJsonAsync<SerieReadDto>();

            Assert.Equal(HttpStatusCode.Created, sRes.StatusCode);

            var newExt = new { Name = "Zénith Suprême", SerieId = serie!.Id };

            var response = await _client.PostAsJsonAsync("/api/extensions", newExt);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            var created = await response.Content.ReadFromJsonAsync<ExtensionReadDto>();

            var getResponse = await _client.GetAsync("/api/extensions");
            var list = await getResponse.Content.ReadFromJsonAsync<List<ExtensionReadDto>>();
            Assert.Single(list!);
            Assert.Contains(list!, s => s.Id == created.Serie.Id);
        }

        [Fact]
        public async Task CreateExtension_ReturnsBadRequest_WhenSerieDoesNotExist()
        {
            var newExt = new { Name = "Extension Orpheline", SerieId = 999 };

            var response = await _client.PostAsJsonAsync("/api/extensions", newExt);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var getResponse = await _client.GetAsync("/api/extensions");
            var list = await getResponse.Content.ReadFromJsonAsync<List<ExtensionReadDto>>();
            Assert.Empty(list!);
        }

        [Fact]
        public async Task CreateExtension_ReturnsBadRequest_WhenNameAlreadyExists()
        {
            var sRes = await _client.PostAsJsonAsync("/api/series", new { Name = "Série Test" });
            var serie = await sRes.Content.ReadFromJsonAsync<SerieReadDto>();

            var newExt = new { Name = "Extension Orpheline", SerieId = serie!.Id };

            var response = await _client.PostAsJsonAsync("/api/extensions", newExt);
            var response2 = await _client.PostAsJsonAsync("/api/extensions", newExt);

            Assert.Equal(HttpStatusCode.BadRequest, response2.StatusCode);
            var getResponse = await _client.GetAsync($"/api/extensions");
            var list = await getResponse.Content.ReadFromJsonAsync<List<ExtensionReadDto>>();
            Assert.Single(list!);
        }

        [Theory]
        [InlineData(" ")]
        [InlineData("")]
        public async Task CreateExtension_ReturnsBadRequest_WhenNameIsEmpty(string name)
        {
            var sRes = await _client.PostAsJsonAsync("/api/series", new { Name = "Test serie" });
            var serie = await sRes.Content.ReadFromJsonAsync<SerieReadDto>();

            var newExt = new { Name = name, SerieId = serie!.Id };

            var response = await _client.PostAsJsonAsync("/api/extensions", newExt);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var getResponse = await _client.GetAsync($"/api/extensions");
            var list = await getResponse.Content.ReadFromJsonAsync<List<ExtensionReadDto>>();
            Assert.Empty(list!);
        }
    }
 }
