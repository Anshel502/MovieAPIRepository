namespace MovieStoreApi.Services
{
    public class StoreAuditService : IStoreAuditService
    {
        private int _totalSalesProcessed;

        public DateTime StartedAtUtc { get; } = DateTime.UtcNow;

        public void RegisterSale()
        {
            Interlocked.Increment(ref _totalSalesProcessed);
        }

        public int GetTotalProcessedSales() => _totalSalesProcessed;
    }
}
