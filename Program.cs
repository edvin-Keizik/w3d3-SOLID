using SOLID.BusinessLogic;
using SOLID.BusinessLogic.OrderServiceLogic.PaymentType;
using SOLID.Contracts;
using SOLID.Infrastructure;
using SOLID.BusinessLogic.OrderServiceLogic;
using System;

namespace SOLID
{
    public class Program
    {
        static void Main(string[] args)
        {
            ILogger myLogger = new Logger();
            IOrderRepository myRepo = new OrderRepository();
            IPaymentProcessor processor = new PaymentProcessor();
            IFileOrderPresistance presistance = new FileOrderPresistance();
            INotifier notifier = new Notifier();
            IOrderValidator validator = new OrderValidator();

            var methods = new List<IPaymentMethod>
            {
                new PayPalPayment(),
                new CreditCardPayment(),
                new BitcoinPayment()
            };
            var myOrder = new Order { Id = 1, Total = 299, PaymentMethod = "Bitcoin", CustomerEmail = "email@gmail.com"};

            OrderService orderService = new OrderService(myLogger, myRepo, processor, presistance, notifier, validator);
            orderService.ProcessOrder(methods, myOrder);
        }
    }
}