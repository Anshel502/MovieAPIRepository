namespace MovieStoreApi.Services
{
    public interface IStoreAuditService
    {
        void RegisterSale();
        int GetTotalProcessedSales();
        DateTime StartedAtUtc { get; }
    }
}
