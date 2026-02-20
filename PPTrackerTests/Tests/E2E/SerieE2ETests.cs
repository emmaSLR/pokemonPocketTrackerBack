//using pokemonPocketTrackerBank.DTOs;
//using pokemonPocketTrackerBank.Models;
//using PPTrackerTests.Helpers;
//using System.Net;
//using System.Net.Http.Json;
//using Xunit;

//namespace pokemonPocketTrackerBank.Tests.E2E
//{
//    public class SeriesE2ETests : IClassFixture<CustomWebApplicationFactory<Program>>
//    {
//        private readonly HttpClient _client;

//        public SeriesE2ETests(CustomWebApplicationFactory<Program> factory)
//        {
//            _client = factory.CreateClient();
//        }

//        [Fact]
//        public async Task Series_FullCycle_Test()
//        {
//            // --- 1. TEST CREATE ---
//            var createDto = new SerieCreateDto { Name = "Génération 1" };
//            var createResponse = await _client.PostAsJsonAsync("/api/series", createDto);

//            Assert.Equal(HttpStatusCode.OK, createResponse.StatusCode);
//            var createdSerie = await createResponse.Content.ReadFromJsonAsync<SerieModel>();
//            Assert.NotNull(createdSerie);
//            Assert.Equal("Génération 1", createdSerie.Name);

//            // --- 2. TEST GET ALL (Recherche) ---
//            // On cherche avec un filtre name
//            var getAllResponse = await _client.GetAsync($"/api/series?name=%Génération%");
//            var series = await getAllResponse.Content.ReadFromJsonAsync<List<SerieModel>>();

//            Assert.Single(series);
//            Assert.Contains(series, s => s.Name == "Génération 1");

//            // --- 3. TEST UPDATE (Modification du nom) ---
//            var updateDto = new SerieUpdateDto { Name = "Génération Initiale" };
//            var updateResponse = await _client.PutAsJsonAsync($"/api/series/{createdSerie.Id}", updateDto);

//            Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
//            var updatedSerie = await updateResponse.Content.ReadFromJsonAsync<SerieModel>();
//            Assert.Equal("Génération Initiale", updatedSerie.Name);

//            // --- 4. TEST DELETE ---
//            var deleteResponse = await _client.DeleteAsync($"/api/series/{createdSerie.Id}");
//            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

//            // Vérification finale : la série ne doit plus exister
//            var getFinalResponse = await _client.GetAsync($"/api/series?id={createdSerie.Id}");
//            var finalResult = await getFinalResponse.Content.ReadFromJsonAsync<List<SerieModel>>();
//            Assert.Empty(finalResult);
//        }
//    }
//}
