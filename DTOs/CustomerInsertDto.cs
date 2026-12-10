namespace MovieStoreApi.DTOs
{
    public class CustomerInsertDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
    }
}
