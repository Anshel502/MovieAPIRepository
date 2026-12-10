namespace MovieStoreApi.Services
{
    public class VipPricingService : IPricingService
    {
        public string TierName => "vip";

        public decimal CalculateTotal(decimal unitPrice, int quantity)
        {
            decimal subtotal = unitPrice * quantity;
            return Math.Round(subtotal * 0.85m, 2);
        }
    }
}
