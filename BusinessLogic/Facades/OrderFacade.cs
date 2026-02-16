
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
        public async Task PlaceOrder(int orderId, decimal amount, string email, string method)
        {

            ILogger myLogger = new Logger();
            IOrderRepository myRepo = new OrderRepository();
            IFileOrderPresistance presistance = new FileOrderPresistance();
            IOrderValidator validator = new OrderValidator();
            IOrderEventPublisher publisher = new OrderEventPublisher();

            IPaymentStrategy strategy = PaymentStrategyFactory.CreatePaymentMethod(method);
            IPaymentStrategy loggedPayment = new PaymentLoggingDecorator(strategy);
            IPaymentStrategy finalPayment = new PaymentTimingDecorator(loggedPayment);

            publisher.Subscribe(new Notifier());
            publisher.Subscribe(new AuditLogger());

            OrderService orderService = new OrderService();

            var myOrder = new Order { Id = orderId, Total = amount, CustomerEmail = email, PaymentMethod = method};
            await orderService.ProcessOrder(myOrder, validator, myLogger, myRepo, finalPayment, presistance, publisher);
        }
    }
}
