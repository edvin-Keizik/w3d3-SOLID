using SOLID.BusinessLogic.OrderServiceLogic;
using SOLID.BusinessLogic.OrderServiceLogic.PaymentType;
using SOLID.Contracts;

namespace SOLID.BusinessLogic
{
    public class OrderService
    {
        private readonly ILogger _logger;
        private readonly IOrderRepository _repository;
        private readonly IPaymentProcessor _processor;
        private readonly IFileOrderPresistance _presistance;
        private readonly INotifier _notifier;
        private readonly IOrderValidator _validator;

        public OrderService(
            ILogger logger,
            IOrderRepository repository,
            IPaymentProcessor processor,
            IFileOrderPresistance presistance,
            INotifier notifier,
            IOrderValidator validator)
        {
            _logger = logger;
            _repository = repository;
            _processor = processor;
            _presistance = presistance;
            _notifier = notifier;
            _validator = validator;
        }
        public void ProcessOrder(List<IPaymentMethod> methods, Order order)
        {
            _validator.ValidateOrder(order);

            _processor.ProcessPaymentType(order, methods, _logger);

            _presistance.SaveOrderId(order, _repository);

            _notifier.SendEmail(order, _logger);

        }
    }
}
