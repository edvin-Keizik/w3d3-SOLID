using SOLID.Contracts;

namespace SOLID.BusinessLogic.OrderServiceLogic.PaymentType
{
    public class PayPalPayment : IPaymentMethod
    {
        public string SupportedMethod => "PayPal";
        public void ProcessPayment(ILogger logger)
        {
            logger.Log("Paid with PayPal");
        }
    }
}
