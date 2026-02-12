using SOLID.Contracts;

namespace SOLID.BusinessLogic.OrderServiceLogic.PaymentType
{
    public class CreditCardPayment : IPaymentMethod
    {
        public string SupportedMethod => "CreditCard";
        public void ProcessPayment(ILogger logger)
        {
            logger.Log("Paid with credit card");
        }
    }
}
