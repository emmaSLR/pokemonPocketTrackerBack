
using Microsoft.AspNetCore.Http.HttpResults;
using pokemonPocketTrackerBank.DTOs;
using PPTrackerTests.Helpers;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace PPTrackerTests.Tests.E2E.Series
{
    public class DeleteSeriesE2ETests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public DeleteSeriesE2ETests(CustomWebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task DeleteSerie()
        {
            var sResponse = await _client.PostAsJsonAsync("/api/series", new { Name = "Série avec enfants" });
            var serie = await sResponse.Content.ReadFromJsonAsync<SerieReadDto>();

            var deleteResponse = await _client.DeleteAsync($"/api/series/{serie!.Id}");

            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

            var getResponse = await _client.GetAsync("/api/series");
            var list = await getResponse.Content.ReadFromJsonAsync<List<SerieReadDto>>();
            Assert.DoesNotContain(list!, s => s.Id == serie.Id);
        }
    
        [Fact]
        public async Task DeleteSerie_ReturnsNoContent_WhenSerieIsEmpty()
        {
            var createResponse = await _client.PostAsJsonAsync("/api/series", new { Name = "Série à supprimer" });
            var created = await createResponse.Content.ReadFromJsonAsync<SerieReadDto>();

            var deleteResponse = await _client.DeleteAsync($"/api/series/{created!.Id}");

            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

            var getResponse = await _client.GetAsync("/api/series");
            var list = await getResponse.Content.ReadFromJsonAsync<List<SerieReadDto>>();
            Assert.DoesNotContain(list!, s => s.Id == created.Id);
        }

        [Fact]
        public async Task DeleteSerie_ReturnsNotFound_WhenIdDoesNotExist()
        {
            var response = await _client.DeleteAsync("/api/series/9999");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }


        [Fact]
        public async Task DeleteSerie_ReturnsBadRequest_WhenSerieHasExtensions()
        {
            var sResponse = await _client.PostAsJsonAsync("/api/series", new { Name = "Série avec enfants" });
            var serie = await sResponse.Content.ReadFromJsonAsync<SerieReadDto>();

            var extResponse = await _client.PostAsJsonAsync("/api/extensions", new
            {
                Name = "Extension liée",
                SerieId = serie!.Id
            });

            var deleteResponse = await _client.DeleteAsync($"/api/series/{serie.Id}");

            Assert.Equal(HttpStatusCode.BadRequest, deleteResponse.StatusCode);

            var getResponse = await _client.GetAsync("/api/series");
            var list = await getResponse.Content.ReadFromJsonAsync<List<SerieReadDto>>();
            Assert.Contains(list!, s => s.Id == serie.Id);
        }
    }
}
