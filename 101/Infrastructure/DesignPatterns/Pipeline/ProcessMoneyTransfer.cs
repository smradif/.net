namespace _101.Infrastructure.DesignPatterns.Pipeline
{
    public class ProcessMoneyTransfer()
    {
        public static async Task<string> GetTransferLink(MoneyTransferData data)
        {
            var id = Guid.NewGuid();
            return $"http://www.money-transfer.com/{id}";
        }
    }
}
