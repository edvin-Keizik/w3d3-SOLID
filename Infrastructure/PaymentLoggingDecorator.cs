using SOLID.Contracts;
using SOLID.Infrastructure;

namespace SOLID.BusinessLogic.OrderServiceLogic.Decorators
{
    public class PaymentLoggingDecorator : IPaymentStrategy
    {
        private readonly IPaymentStrategy _innerStrategy;

        public PaymentLoggingDecorator(IPaymentStrategy innerStrategy)
        {
            _innerStrategy = innerStrategy;
        }

        public void ProcessPayment(ILogger logger, decimal amount)
        {
            if (AppSettings.Instance.EnablePaymentLogging)
            {
                logger.Log($"[LOG] Starting payment process for amount: {amount}");
            }

            _innerStrategy.ProcessPayment(logger, amount);

            if (AppSettings.Instance.EnablePaymentLogging)
            {
                logger.Log("[LOG] Payment process finished.");
            }
        }
    }
}