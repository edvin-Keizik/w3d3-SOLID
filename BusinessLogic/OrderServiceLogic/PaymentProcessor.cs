using SOLID.Contracts;

namespace SOLID.BusinessLogic.OrderServiceLogic
{
    public class PaymentProcessor : IPaymentProcessor
    {
        public void ProcessPaymentType(Order order, IEnumerable<IPaymentMethod> avalibleMethods, ILogger logger)
        {
            var handler = avalibleMethods.FirstOrDefault(m => m.SupportedMethod == order.PaymentMethod);

            if (handler != null) 
            {
                handler.ProcessPayment(logger);
            }
            else
            {
                logger.Log("Error: This payment method is not available.");
            }
        }
    }
}
