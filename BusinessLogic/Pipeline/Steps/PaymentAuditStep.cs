using SOLID.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID.BusinessLogic.Pipeline.Steps
{
    public class PaymentAuditStep : IPaymentStep
    {
        public async Task Handle(Order order, ILogger logger, Func<Task> next)
        {
            logger.Log($"[Pipeline] Audit: Payment of {order.Total} recorded");
            await next();
        }
    }
}
