namespace SOLID.Contracts
{
    public interface ICryptoPayment : IPaymentStrategy
    {
        void ProcessWithWallet(ILogger logger);
    }
}
