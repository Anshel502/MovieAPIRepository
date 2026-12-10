namespace MovieStoreApi.DTOs
{
    public class ExternalMovieDto
    {
        public string Title { get; set; } = string.Empty;
        public string Director { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public string ReleaseDate { get; set; } = string.Empty;
        public decimal? StoreReferencePrice { get; set; }
        public string Currency { get; set; } = string.Empty;
        public string Synopsis { get; set; } = string.Empty;
    }
}
