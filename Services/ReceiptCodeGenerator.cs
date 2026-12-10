namespace MovieStoreApi.Services
{
    public class ReceiptCodeGenerator : IReceiptCodeGenerator
    {
        public string GenerateCode()
        {
            return $"MOV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";
        }
    }
}
