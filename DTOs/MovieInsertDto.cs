namespace MovieStoreApi.DTOs
{
    public class MovieInsertDto
    {
        public string Title { get; set; } = string.Empty;
        public int ReleaseYear { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Format { get; set; } = "Blu-ray";
        public int GenreId { get; set; }
        public int DirectorId { get; set; }
    }
}
