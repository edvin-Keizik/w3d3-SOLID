using SOLID.Contracts;

namespace SOLID.BusinessLogic.OrderServiceLogic.PaymentType
{
    public class CreditCardPayment : IPaymentStrategy
    {
        public void ProcessPayment(ILogger logger, decimal amount)
        {
            logger.Log($"Paid {amount}$ with credit card");
        }
    }
}
