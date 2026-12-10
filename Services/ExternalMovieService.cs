using MovieStoreApi.DTOs;
using System.Text.Json;

namespace MovieStoreApi.Services
{
    public class ExternalMovieService : IExternalMovieService
    {
        private readonly HttpClient _httpClient;

        public ExternalMovieService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<ExternalMovieDto>> SearchMoviesAsync(string title)
        {
            var query = string.IsNullOrWhiteSpace(title) ? "Inception" : title.Trim();
            var response = await _httpClient.GetAsync($"search?term={Uri.EscapeDataString(query)}&media=movie&entity=movie&limit=5");

            if (!response.IsSuccessStatusCode)
            {
                return Enumerable.Empty<ExternalMovieDto>();
            }

            var json = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var parsed = JsonSerializer.Deserialize<ItunesSearchResponse>(json, options);
            if (parsed?.Results == null)
            {
                return Enumerable.Empty<ExternalMovieDto>();
            }

            return parsed.Results.Select(item => new ExternalMovieDto
            {
                Title = item.TrackName ?? "Sin título",
                Director = item.ArtistName ?? "Desconocido",
                Genre = item.PrimaryGenreName ?? "General",
                ReleaseDate = item.ReleaseDate ?? string.Empty,
                StoreReferencePrice = item.TrackPrice,
                Currency = item.Currency ?? "USD",
                Synopsis = item.LongDescription ?? item.ShortDescription ?? "Sin sinopsis disponible."
            });
        }

        private sealed class ItunesSearchResponse
        {
            public int ResultCount { get; set; }
            public List<ItunesMovieItem>? Results { get; set; }
        }

        private sealed class ItunesMovieItem
        {
            public string? TrackName { get; set; }
            public string? ArtistName { get; set; }
            public string? PrimaryGenreName { get; set; }
            public string? ReleaseDate { get; set; }
            public decimal? TrackPrice { get; set; }
            public string? Currency { get; set; }
            public string? ShortDescription { get; set; }
            public string? LongDescription { get; set; }
        }
    }
}
