using SOLID.Contracts;

namespace SOLID.BusinessLogic.OrderServiceLogic.PaymentType
{
    public class BitcoinPayment : ICryptoPayment
    {
        public string SupportedMethod => "Bitcoin";
        public void ProcessPayment(ILogger logger)
        {
            logger.Log("Bitcoin payment initiated. Waiting for wallet...");
            ProcessWithWallet(logger);
        }
        public void ProcessWithWallet(ILogger logger)
        {
            logger.Log($"Processing Bitcoin with Wallet");
        }
    }
}
