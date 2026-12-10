namespace MovieStoreApi.Services
{
    public interface IPricingService
    {
        decimal CalculateTotal(decimal unitPrice, int quantity);
        string TierName { get; }
    }
}
