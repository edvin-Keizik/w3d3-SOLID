using SOLID.Contracts;

namespace SOLID.BusinessLogic.OrderServiceLogic
{
    public class Notifier : IOrderObserver
    {
        public void Update(Order order, ILogger logger) =>
            logger.Log($"[Email] Sending confirmation to {order.CustomerEmail} for Order #{order.Id}");
    }
}
