using SOLID.BusinessLogic.OrderServiceLogic.PaymentType;
using SOLID.Contracts;

namespace SOLID.BusinessLogic.OrderServiceLogic
{
    public static class PaymentStrategyFactory
    {
        public static IPaymentStrategy CreatePaymentMethod(string paymentMwthod)
        {
            return paymentMwthod.ToLower() switch
            {
                "paypal" => new PayPalPayment(),
                "creditcard" => new CreditCardPayment(),
                "banktransfer" => new BankTransferPayment(),
                "bitcoin" => new BitcoinPayment(),
                _ => throw new ArgumentException("Invalid paymen method")
            };
        }
    }
}
