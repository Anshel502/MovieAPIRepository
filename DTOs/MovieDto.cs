namespace MovieStoreApi.DTOs
{
    public class MovieDto
    {
        public int MovieId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int ReleaseYear { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Format { get; set; } = string.Empty;
        public int GenreId { get; set; }
        public string GenreName { get; set; } = string.Empty;
        public int DirectorId { get; set; }
        public string DirectorName { get; set; } = string.Empty;
    }
}
