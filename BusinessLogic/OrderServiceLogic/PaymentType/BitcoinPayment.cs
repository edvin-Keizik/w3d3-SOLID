
using SOLID.Contracts;

namespace SOLID.BusinessLogic.OrderServiceLogic.PaymentType
{
    public class BitcoinPayment : ICryptoPayment
    {
        public void ProcessPayment(ILogger logger, decimal amount)
        {
            logger.Log($"Bitcoin payment initiated. Waiting for wallet...({amount}$)");
            ProcessWithWallet(logger);
        }
        public void ProcessWithWallet(ILogger logger)
        {
            logger.Log($"Processing Bitcoin with Wallet");
        }
    }
}
