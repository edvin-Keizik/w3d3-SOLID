using SOLID.Contracts;

namespace SOLID.BusinessLogic.OrderServiceLogic
{
    public class Notifier : INotifier, IOrderObserver
    {
        public void SendEmail(Order order, ILogger logger)
        {
            if (order.CustomerEmail != null)
            {
                logger.Log($"Email sent to {order.CustomerEmail}");
            }
        }
        public void Update(Order order, ILogger logger) =>
            logger.Log($"[Email] Sending confirmation to {order.CustomerEmail} for Order #{order.Id}");
    }
}
