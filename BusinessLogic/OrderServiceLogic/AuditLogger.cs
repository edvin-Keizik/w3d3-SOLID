using SOLID.Contracts;

namespace SOLID.BusinessLogic.OrderServiceLogic
{
    public class AuditLogger : IOrderObserver
    {
        public void Update(Order order, ILogger logger) =>
            logger.Log($"[Audit] Recording order #{order.Id} into the permanent business archive.");
    }
}
