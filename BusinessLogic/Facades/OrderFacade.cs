
using SOLID.BusinessLogic.Observers;
using SOLID.BusinessLogic.OrderServiceLogic;
using SOLID.BusinessLogic.OrderServiceLogic.Decorators;
using SOLID.BusinessLogic.OrderServiceLogic.PaymentType;
using SOLID.Contracts;
using SOLID.Infrastructure;

namespace SOLID.BusinessLogic.Facades
{
    public class OrderFacade : IOrderFacade
    {
        public void PlaceOrder(int orderId, decimal amount, string email)
        {
            ILogger myLogger = new Logger();
            IOrderRepository myRepo = new OrderRepository();
            IFileOrderPresistance presistance = new FileOrderPresistance();
            INotifier notifier = new Notifier();
            IOrderValidator validator = new OrderValidator();
            IOrderEventPublisher publisher = new OrderEventPublisher();

            IPaymentStrategy basePayment = new BitcoinPayment();
            IPaymentStrategy loggedPayment = new PaymentLoggingDecorator(basePayment);
            IPaymentStrategy finalPayment = new PaymentTimingDecorator(loggedPayment);

            publisher.Subscribe(new Notifier());
            publisher.Subscribe(new AuditLogger());

            OrderService orderService = new OrderService(myLogger, myRepo, finalPayment, presistance, notifier, validator, publisher);

            var myOrder = new Order { Id = orderId, Total = amount, CustomerEmail = email };
            orderService.ProcessOrder(myOrder);
        }
    }
}
