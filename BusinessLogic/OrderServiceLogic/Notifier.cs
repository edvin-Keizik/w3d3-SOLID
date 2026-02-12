using SOLID.Contracts;

namespace SOLID.BusinessLogic.OrderServiceLogic
{
    public class Notifier : INotifier
    {
        public void SendEmail(Order order, ILogger logger)
        {
            if (order.CustomerEmail != null)
            {
                logger.Log($"Email sent to {order.CustomerEmail}");
            }
        }
    }
}
