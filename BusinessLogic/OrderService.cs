using SOLID.BusinessLogic.OrderServiceLogic;
using SOLID.BusinessLogic.OrderServiceLogic.PaymentType;
using SOLID.Contracts;

namespace SOLID.BusinessLogic
{
    public class OrderService
    {
        private readonly ILogger _logger;
        private readonly IOrderRepository _repository;
        private readonly IPaymentStrategy _strategy;
        private readonly IFileOrderPresistance _presistance;
        private readonly INotifier _notifier;
        private readonly IOrderValidator _validator;
        private readonly IOrderEventPublisher _eventPublisher;

        public OrderService(
            ILogger logger,
            IOrderRepository repository,
            IPaymentStrategy strategy,
            IFileOrderPresistance presistance,
            INotifier notifier,
            IOrderValidator validator,
            IOrderEventPublisher eventPublisher)
        {
            _logger = logger;
            _repository = repository;
            _strategy = strategy;
            _presistance = presistance;
            _notifier = notifier;
            _validator = validator;
            _eventPublisher = eventPublisher;
        }
        public void ProcessOrder(Order order)
        {
            _validator.ValidateOrder(order);

            _strategy.ProcessPayment(_logger, order.Total);

            _presistance.SaveOrderId(order, _repository);

            _eventPublisher.Notify(order, _logger);

            _notifier.SendEmail(order, _logger);
        }
    }
}
