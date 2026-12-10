namespace MovieStoreApi.Services
{
    public class RegularPricingService : IPricingService
    {
        public string TierName => "regular";

        public decimal CalculateTotal(decimal unitPrice, int quantity)
        {
            return Math.Round(unitPrice * quantity, 2);
        }
    }
}
