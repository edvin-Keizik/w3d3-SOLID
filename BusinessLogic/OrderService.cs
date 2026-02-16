using SOLID.Contracts;

namespace SOLID.BusinessLogic
{
    public class OrderService
    {      
        public async Task ProcessOrder(
            Order order,
            IOrderValidator validator,
            ILogger logger,
            IOrderRepository repository,
            IPaymentStrategy strategy,
            IFileOrderPresistance presistance,
            IOrderEventPublisher eventPublisher)
        {

            var pipeline = PaymentPipelineFactory.Create(strategy, validator, eventPublisher);

            await pipeline.Execute(order, logger);

            presistance.SaveOrderId(order, repository);
        }
    }
}
