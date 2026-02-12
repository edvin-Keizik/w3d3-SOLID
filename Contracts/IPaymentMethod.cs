using SOLID.Infrastructure;

namespace SOLID.Contracts
{
    public interface IPaymentMethod
    {
        string SupportedMethod { get; }
        void ProcessPayment(ILogger logger);
    }
}
