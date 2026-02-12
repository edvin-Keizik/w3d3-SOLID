namespace SOLID.Contracts
{
    public interface ICryptoPayment : IPaymentMethod
    {
        void ProcessWithWallet(ILogger logger);
    }
}
