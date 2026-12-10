namespace MovieStoreApi.DTOs
{
    public class SaleUpdateDto
    {
        public int Quantity { get; set; }
        public string CustomerTier { get; set; } = "regular";
        public int MovieId { get; set; }
        public int CustomerId { get; set; }
    }
}
